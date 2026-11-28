using System.ComponentModel;
using BattlefieldCSharp.Model;

namespace BattlefieldCSharp.Controls;

/// <summary>
/// Dolny pasek inicjatywy: 6 kwadratowych kafelków (numer + nazwa jednostki w środku)
/// i obok nich przycisk z klepsydrą kończący turę.
/// Sam nie trzyma logiki tury – tylko pokazuje kolejność i krzyczy EndTurnRequested.
/// </summary>
public partial class InitiativeBar : UserControl
{
    /// <summary>Ile miejsc w kolejce pokazuje pasek.</summary>
    public const int SlotCount = 6;

    private const int TileSize = 72;

    private readonly List<InitiativeTile> _tiles = new();
    private Color _accentColor = Color.FromArgb(214, 180, 90);
    private int _activeIndex;

    /// <summary>Kliknięto klepsydrę – czas na koniec tury.</summary>
    public event EventHandler? EndTurnRequested;

    public InitiativeBar()
    {
        InitializeComponent();
        BuildTiles();
    }

    [Category("Initiative")]
    [DefaultValue("Kolejność tur")]
    public string Title
    {
        get => lblTitle.Text;
        set => lblTitle.Text = value;
    }

    /// <summary>Kolor podświetlenia aktywnego kafelka i piasku w klepsydrze.</summary>
    [Category("Initiative")]
    [DefaultValue(typeof(Color), "214, 180, 90")]
    public Color AccentColor
    {
        get => _accentColor;
        set
        {
            _accentColor = value;
            foreach (var tile in _tiles)
                tile.Accent = value;
            btnEndTurn.Invalidate();
        }
    }

    /// <summary>Który kafelek jest podświetlony jako „teraz rusza się ten”.</summary>
    [Browsable(false)]
    public int ActiveIndex
    {
        get => _activeIndex;
        set
        {
            _activeIndex = Math.Clamp(value, 0, SlotCount - 1);
            RefreshHighlight();
        }
    }

    /// <summary>Ile kafelków ma przypisaną jednostkę (reszta jest pusta).</summary>
    [Browsable(false)]
    public int FilledSlots => _tiles.Count(t => !t.IsEmpty);

    /// <summary>Wstawia jednostki w kolejność inicjatywy (max SlotCount, nadmiar jest obcinany).</summary>
    public void SetOrder(IEnumerable<Unit> units)
    {
        var list = units.Take(SlotCount).ToList();

        for (int i = 0; i < _tiles.Count; i++)
            _tiles[i].SetUnit(i < list.Count ? list[i] : null);

        ActiveIndex = 0;
    }

    /// <summary>Czyści całą kolejkę.</summary>
    public void ClearOrder()
    {
        foreach (var tile in _tiles)
            tile.SetUnit(null);

        ActiveIndex = 0;
    }

    /// <summary>Przesuwa podświetlenie na następną jednostkę (po ostatniej wraca na początek).</summary>
    public void Advance()
    {
        int filled = FilledSlots;
        if (filled == 0) return;

        ActiveIndex = (_activeIndex + 1) % filled;
    }

    // Kafelki są identyczne, więc robimy je pętlą zamiast klikać sześć razy w designerze.
    private void BuildTiles()
    {
        flpTiles.SuspendLayout();

        for (int i = 0; i < SlotCount; i++)
        {
            var tile = new InitiativeTile(i + 1, TileSize, _accentColor);
            _tiles.Add(tile);
            flpTiles.Controls.Add(tile);
        }

        // Przycisk siedzi w tym samym FlowLayoutPanelu, więc przestawiamy go na koniec –
        // ma być po prawej stronie listy, a nie przed nią.
        flpTiles.Controls.SetChildIndex(btnEndTurn, flpTiles.Controls.Count - 1);

        flpTiles.ResumeLayout(true);
        RefreshHighlight();
    }

    private void RefreshHighlight()
    {
        for (int i = 0; i < _tiles.Count; i++)
            _tiles[i].Active = i == _activeIndex && !_tiles[i].IsEmpty;
    }

    private void btnEndTurn_Click(object? sender, EventArgs e) => EndTurnRequested?.Invoke(this, EventArgs.Empty);

    // Klepsydra rysowana ręcznie (dwa trójkąty + ramki) – nie zależy od czcionki z emoji.
    private void btnEndTurn_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        const int glassWidth = 26;
        const int glassHeight = 38;
        const int capHeight = 3;

        int left = (btnEndTurn.ClientSize.Width - glassWidth) / 2;
        int top = (btnEndTurn.ClientSize.Height - glassHeight) / 2;
        int right = left + glassWidth;
        int bottom = top + glassHeight;
        int centerX = left + glassWidth / 2;
        int waist = top + glassHeight / 2;

        using var frame = new SolidBrush(Color.FromArgb(225, 230, 238));
        using var sand = new SolidBrush(_accentColor);

        // górna i dolna podstawka
        g.FillRectangle(frame, left, top, glassWidth, capHeight);
        g.FillRectangle(frame, left, bottom - capHeight, glassWidth, capHeight);

        // szkło: trójkąt w dół i trójkąt w górę, stykające się w przewężeniu
        g.FillPolygon(sand, new[]
        {
            new Point(left + 2, top + capHeight),
            new Point(right - 2, top + capHeight),
            new Point(centerX, waist)
        });
        g.FillPolygon(sand, new[]
        {
            new Point(centerX, waist),
            new Point(left + 2, bottom - capHeight),
            new Point(right - 2, bottom - capHeight)
        });
    }

    /// <summary>
    /// Jeden kafelek kolejki: kwadrat z numerem u góry i nazwą jednostki na środku.
    /// </summary>
    private sealed class InitiativeTile : Panel
    {
        private static readonly Color EmptyBack = Color.FromArgb(32, 35, 43);
        private static readonly Color FilledBack = Color.FromArgb(38, 42, 51);
        private static readonly Color IdleBorder = Color.FromArgb(55, 60, 70);

        private readonly Label _lblOrder;
        private readonly Label _lblName;
        private Color _accent;
        private bool _active;

        public InitiativeTile(int order, int size, Color accent)
        {
            _accent = accent;

            Size = new Size(size, size);
            Margin = new Padding(0, 0, 10, 0);
            Padding = new Padding(5, 4, 5, 6);
            BackColor = EmptyBack;

            _lblOrder = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 126, 138),
                Height = 15,
                Text = order.ToString(),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _lblName = new Label
            {
                AutoEllipsis = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 126, 138),
                Text = "—",
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(_lblName);
            Controls.Add(_lblOrder);
        }

        public bool IsEmpty { get; private set; } = true;

        public Color Accent
        {
            get => _accent;
            set
            {
                _accent = value;
                ApplyStyle();
            }
        }

        public bool Active
        {
            get => _active;
            set
            {
                if (_active == value) return;
                _active = value;
                ApplyStyle();
            }
        }

        public void SetUnit(Unit? unit)
        {
            IsEmpty = unit == null;
            _lblName.Text = unit?.Name ?? "—";
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            BackColor = IsEmpty ? EmptyBack : FilledBack;
            _lblName.ForeColor = IsEmpty ? Color.FromArgb(90, 95, 105)
                               : _active ? _accent
                               : Color.White;
            _lblOrder.ForeColor = _active && !IsEmpty ? _accent : Color.FromArgb(120, 126, 138);
            Invalidate();
        }

        // Ramka: zwykła cienka, a dla aktywnej jednostki grubsza w kolorze akcentu.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            bool highlight = _active && !IsEmpty;
            using var pen = new Pen(highlight ? _accent : IdleBorder, highlight ? 2f : 1f);
            float inset = pen.Width / 2f;

            e.Graphics.DrawRectangle(pen, inset, inset,
                ClientSize.Width - pen.Width, ClientSize.Height - pen.Width);
        }
    }
}
