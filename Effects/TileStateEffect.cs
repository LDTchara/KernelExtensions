using Hacknet;
using KernelExtensions.Managers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace KernelExtensions.Effects
{
    /// <summary>方框状态平铺效果的状态。</summary>
    public enum TileStateEffectMode
    {
        /// <summary>空闲：所有最小单位固定为状态 1。</summary>
        Idle,
        /// <summary>运行：每个最小单位独立随机切换状态。</summary>
        Running,
    }

    /// <summary>
    /// 方框状态平铺效果：空闲 / 运行两种状态。
    ///
    /// <para>
    /// 最小单位以 10×10 像素为基准：
    /// <list type="bullet">
    ///   <item>A：10×10 背景色正方形，始终铺满；</item>
    ///   <item>B：8×8 前景色正方形，位于 A 正中；</item>
    ///   <item>C：6×6 正方形，位于 B 正中；状态 1 时露出背景，状态 2 时为前景色。</item>
    /// </list>
    /// 三种状态：
    /// <list type="number">
    ///   <item>B 显示、C 不显示（8×8 前景色外框，中央露出背景）；</item>
    ///   <item>B 显示、C 显示（8×8 实心前景色）；</item>
    ///   <item>B、C 都不显示（仅背景色）。</item>
    /// </list>
    /// 空闲时所有单元恒为状态 1；运行时每个单元按概率独立刷新状态。
    /// </para>
    ///
    /// <para>
    /// 颜色可以传静态 <see cref="Color"/>（<see cref="BackgroundColor"/>/<see cref="ForegroundColor"/>），
    /// 也可以传 CustomColor 字符串（<see cref="BackgroundColorSpec"/>/<see cref="ForegroundColorSpec"/>）。
    /// 字符串优先；静态色解析一次，动态色（LDTchara / RGB / Gradient / 动态预设）每次 Draw 重算。
    /// </para>
    ///
    /// <para>
    /// 平铺从目标矩形左上角开始，边缘的半个单元会被裁剪到目标矩形内。
    /// 每个单元各自持有一个 xorshift RNG；所有单元按统一的 <see cref="StateChangeInterval"/> 同时重新掷状态。
    /// </para>
    /// </summary>
    public sealed class TileStateEffect
    {
        /// <summary>基准最小单位边长（像素）。</summary>
        public const int BaseUnitSize = 10;
        /// <summary>基准 B 正方形边长（像素）。</summary>
        public const int BaseOuterSize = 8;
        /// <summary>基准 C 正方形边长（像素）。</summary>
        public const int BaseInnerSize = 6;

        /// <summary>一个平铺单元的状态。</summary>
        private struct Tile
        {
            /// <summary>1 / 2 / 3。</summary>
            public byte State;
            /// <summary>本单元独立的 xorshift RNG 状态。</summary>
            public uint RngState;
        }

        /// <summary>只用于给各单元播种；各单元后续的状态全部用自己的 RngState。</summary>
        private readonly Random _seedRng = new();

        private Tile[] _tiles = Array.Empty<Tile>();
        private int _columns;
        private int _rows;
        private float _changeTimer;

        private TileStateEffectMode _mode = TileStateEffectMode.Idle;

        /// <summary>
        /// 背景色 / A 与状态 1 中 C 露出的颜色，作为静态颜色或 <see cref="BackgroundColorSpec"/> 的回退值。
        /// 默认暗红，仅作默认值，作者可配。
        /// </summary>
        public Color BackgroundColor { get; set; } = new Color(49, 5, 5);

        /// <summary>
        /// 前景色 / B、状态 2 中 C 的颜色，作为静态颜色或 <see cref="ForegroundColorSpec"/> 的回退值。
        /// 默认亮红，仅作默认值，作者可配。
        /// </summary>
        public Color ForegroundColor { get; set; } = new Color(251, 5, 5);

        /// <summary>
        /// CustomColor 背景色字符串；非空时优先于 <see cref="BackgroundColor"/>。
        /// 支持预设、hex/RGB/命名色、LDTchara/RGB、Gradient；动态色每次 Draw 重算。
        /// </summary>
        public string BackgroundColorSpec { get; set; }

        /// <summary>
        /// CustomColor 前景色字符串；非空时优先于 <see cref="ForegroundColor"/>。
        /// 支持预设、hex/RGB/命名色、LDTchara/RGB、Gradient；动态色每次 Draw 重算。
        /// </summary>
        public string ForegroundColorSpec { get; set; }

        /// <summary>每个颜色槽独立缓存：避免每帧重复解析，同时保证动态色每帧按时间重算。</summary>
        private sealed class ColorSpecCache
        {
            private string _spec;
            private Color _fallback;
            private CustomColorManager.DynColorConfig _dynamic;
            private Color _static;

            public Color Resolve(string spec, Color fallback)
            {
                if (string.IsNullOrWhiteSpace(spec))
                {
                    _spec = null;
                    _dynamic = null;
                    _fallback = fallback;
                    _static = fallback;
                    return fallback;
                }

                if (!string.Equals(_spec, spec, StringComparison.Ordinal) || !_fallback.Equals(fallback))
                {
                    _spec = spec;
                    _fallback = fallback;
                    _dynamic = CustomColorManager.ParseColorString(spec);
                    _static = _dynamic == null
                        ? CustomColorManager.GetDynamicColor(spec, fallback)
                        : fallback;
                }

                return _dynamic != null
                    ? CustomColorManager.CalcColor(_dynamic, OS.currentElapsedTime)
                    : _static;
            }
        }

        private readonly ColorSpecCache _backgroundCache = new();
        private readonly ColorSpecCache _foregroundCache = new();

        /// <summary>最小单位放大比例。1 = 10×10px；例如 2 = 20×20px。非正数/非有限值按 1 处理。</summary>
        public float UnitScale { get; set; } = 1f;

        /// <summary>状态 1（B 显示、C 不显示）的概率，0~1。参与归一化。</summary>
        public float State1Probability { get; set; } = 0.5f;

        /// <summary>状态 2（B、C 都显示）的概率，0~1。参与归一化。</summary>
        public float State2Probability { get; set; } = 0.25f;

        /// <summary>状态 3（B、C 都不显示）的概率，0~1。参与归一化。</summary>
        public float State3Probability { get; set; } = 0.25f;

        /// <summary>
        /// 运行态每隔多少秒让所有最小单位同时重新掷一次状态。
        /// 0 或负值 = 每次 Update 都重掷；默认 0.5 秒。
        /// 重新掷时每个单元仍用各自 RNG 独立选择，因此单个单元可能连续两次保持同一状态。
        /// </summary>
        public float StateChangeInterval { get; set; } = 0.5f;

        /// <summary>当前状态（空闲 / 运行）。切换时立即重置或随机化现有单元。</summary>
        public TileStateEffectMode Mode
        {
            get => _mode;
            set
            {
                if (_mode == value) return;
                _mode = value;
                if (_mode == TileStateEffectMode.Idle)
                {
                    ForceIdle();
                    _changeTimer = 0f;
                }
                else
                {
                    RandomizeAll();
                    _changeTimer = GetInterval();
                }
            }
        }

        /// <summary><see cref="Mode"/> 的布尔便捷写法。</summary>
        public bool IsRunning
        {
            get => _mode == TileStateEffectMode.Running;
            set => Mode = value ? TileStateEffectMode.Running : TileStateEffectMode.Idle;
        }

        /// <summary>
        /// 重置当前网格：空闲时全部恢复状态 1；运行时重新播种并随机化。
        /// 尚未首次 Draw 时没有单元可重置，下一次 Draw 会按当前状态初始化。
        /// </summary>
        public void Reset()
        {
            for (int i = 0; i < _tiles.Length; i++)
                InitializeTile(ref _tiles[i]);
            _changeTimer = _mode == TileStateEffectMode.Running ? GetInterval() : 0f;
        }

        /// <summary>运行态按当前概率重新随机化所有已存在单元；空闲态恢复为状态 1。</summary>
        public void Randomize()
        {
            if (_tiles.Length == 0) return;
            if (_mode == TileStateEffectMode.Running)
            {
                RandomizeAll();
                _changeTimer = GetInterval();
            }
            else
            {
                ForceIdle();
            }
        }

        /// <summary>按当前模式推进状态切换；空闲态不做任何事，暂停时传 dt=0 即可冻结。</summary>
        public void Update(float dt)
        {
            if (_mode != TileStateEffectMode.Running || _tiles.Length == 0 || !(dt > 0f)) return;

            float interval = GetInterval();
            if (interval <= 0f)
            {
                RandomizeAll();
                _changeTimer = 0f;
                return;
            }

            if (_changeTimer > interval) _changeTimer = interval;
            _changeTimer -= dt;
            if (_changeTimer <= 0f)
            {
                RandomizeAll();
                _changeTimer = interval;
            }
        }

        /// <summary>把最小单位平铺到目标矩形中。</summary>
        public void Draw(SpriteBatch spriteBatch, Rectangle dest)
        {
            if (spriteBatch == null || dest.Width <= 0 || dest.Height <= 0) return;

            float scale = UnitScale;
            if (float.IsNaN(scale) || float.IsInfinity(scale) || scale <= 0f) scale = 1f;
            // 防止极端比例把后续乘法/取整推到溢出；正常使用不会碰到这个上限。
            scale = Math.Min(scale, 10000f);

            int tileSize = Math.Max(1, (int)Math.Round(BaseUnitSize * (double)scale));
            int columns = (dest.Width + tileSize - 1) / tileSize;
            int rows = (dest.Height + tileSize - 1) / tileSize;
            EnsureGrid(columns, rows);

            int bSize = Math.Min(tileSize, (int)Math.Round(BaseOuterSize * (double)scale));
            int cSize = Math.Min(bSize, (int)Math.Round(BaseInnerSize * (double)scale));
            if (bSize < 0) bSize = 0;
            if (cSize < 0) cSize = 0;
            // 极小比例下 8 和 6 可能被取整成同一尺寸；保留至少 1px 的 B 环，
            // 否则状态 1 会退化成只剩背景、和状态 3 无法区分。
            if (cSize >= bSize) cSize = Math.Max(0, bSize - 1);

            int bOffset = (tileSize - bSize) / 2;
            int cOffset = (tileSize - cSize) / 2;

            Color background = _backgroundCache.Resolve(BackgroundColorSpec, BackgroundColor);
            Color foreground = _foregroundCache.Resolve(ForegroundColorSpec, ForegroundColor);

            // A 始终是背景色；因为平铺覆盖整个目标矩形，先整体铺一次背景等价于逐 A 绘制，
            // 且不会因半透明背景在重叠处叠加。
            spriteBatch.Draw(Utils.white, dest, background);

            int index = 0;
            for (int row = 0; row < rows; row++)
            {
                int tileY = dest.Y + row * tileSize;
                for (int col = 0; col < columns; col++, index++)
                {
                    byte state = _tiles[index].State;
                    if (state == 3 || bSize == 0) continue;

                    int tileX = dest.X + col * tileSize;
                    Rectangle b = new(tileX + bOffset, tileY + bOffset, bSize, bSize);

                    if (state == 2)
                    {
                        // B、C 都是前景色；直接画完整 B 即可，避免半透明前景在 C 处叠加两次。
                        DrawClipped(spriteBatch, b, foreground, dest);
                    }
                    else
                    {
                        // 状态 1：B 显示，C 露出背景 → 画 B \ C 的四条边框。
                        // 这等价于按 A → B → C 叠放，但不会在半透明前景/背景时把重叠处叠两次。
                        if (cSize <= 0)
                        {
                            DrawClipped(spriteBatch, b, foreground, dest);
                            continue;
                        }

                        int cX = tileX + cOffset;
                        int cY = tileY + cOffset;
                        int cRight = cX + cSize;
                        int cBottom = cY + cSize;
                        int bRight = b.Right;
                        int bBottom = b.Bottom;

                        DrawClipped(spriteBatch,
                            new Rectangle(b.X, b.Y, b.Width, Math.Max(0, cY - b.Y)),
                            foreground, dest);
                        DrawClipped(spriteBatch,
                            new Rectangle(b.X, cBottom, b.Width, Math.Max(0, bBottom - cBottom)),
                            foreground, dest);
                        DrawClipped(spriteBatch,
                            new Rectangle(b.X, cY, Math.Max(0, cX - b.X), Math.Max(0, cBottom - cY)),
                            foreground, dest);
                        DrawClipped(spriteBatch,
                            new Rectangle(cRight, cY, Math.Max(0, bRight - cRight), Math.Max(0, cBottom - cY)),
                            foreground, dest);
                    }
                }
            }
        }

        private void EnsureGrid(int columns, int rows)
        {
            if (columns <= 0 || rows <= 0)
            {
                _tiles = Array.Empty<Tile>();
                _columns = 0;
                _rows = 0;
                return;
            }

            if (_columns == columns && _rows == rows && _tiles.Length == columns * rows) return;

            _columns = columns;
            _rows = rows;
            _tiles = new Tile[columns * rows];
            for (int i = 0; i < _tiles.Length; i++)
                InitializeTile(ref _tiles[i]);
            if (_mode == TileStateEffectMode.Running)
                _changeTimer = GetInterval();
        }

        private void InitializeTile(ref Tile tile)
        {
            tile.RngState = NextSeed();
            tile.State = 1;

            if (_mode != TileStateEffectMode.Running) return;

            tile.State = PickRandomState(ref tile.RngState);
        }

        private void ForceIdle()
        {
            for (int i = 0; i < _tiles.Length; i++)
                _tiles[i].State = 1;
        }

        private void RandomizeAll()
        {
            for (int i = 0; i < _tiles.Length; i++)
            {
                ref Tile tile = ref _tiles[i];
                tile.State = PickRandomState(ref tile.RngState);
            }
        }

        private uint NextSeed()
        {
            uint seed = (uint)_seedRng.Next();
            return seed == 0u ? 0x9E3779B9u : seed;
        }

        private float GetInterval()
        {
            float interval = StateChangeInterval;
            return float.IsNaN(interval) || float.IsInfinity(interval) || interval <= 0f ? 0f : interval;
        }

        private byte PickRandomState(ref uint rngState)
        {
            float p1 = Clamp01(State1Probability);
            float p2 = Clamp01(State2Probability);
            float p3 = Clamp01(State3Probability);
            float sum = p1 + p2 + p3;
            if (sum <= 0f) return 1;

            float r = NextFloat(ref rngState) * sum;
            if (r < p1) return 1;
            if (r < p1 + p2) return 2;
            return 3;
        }

        private static float Clamp01(float value)
        {
            if (float.IsNaN(value) || value <= 0f) return 0f;
            return value >= 1f ? 1f : value;
        }

        /// <summary>单元独立 xorshift32；返回 [0,1)。调用方保证 state 非 0。</summary>
        private static float NextFloat(ref uint state)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return (state & 0x00FFFFFFu) / 16777216f;
        }

        private static void DrawClipped(SpriteBatch spriteBatch, Rectangle rect, Color color, Rectangle bounds)
        {
            if (rect.Width <= 0 || rect.Height <= 0) return;
            Rectangle clipped = Rectangle.Intersect(rect, bounds);
            if (clipped.Width <= 0 || clipped.Height <= 0) return;
            spriteBatch.Draw(Utils.white, clipped, color);
        }
    }
}
