using System.Drawing.Drawing2D;

namespace SecantMethodNumSolJavier.UI;

public sealed class SplitContainerGripManager : IDisposable
{
    private readonly SplitContainer _splitter;
    private readonly ToolTip _toolTip = new();

    private readonly Color _normalBackColor = Color.FromArgb(224, 227, 233);
    private readonly Color _hoverBackColor = Color.FromArgb(203, 213, 225);
    private readonly Color _borderColor = Color.FromArgb(175, 182, 196);
    private readonly Color _gripDotColor = Color.FromArgb(95, 105, 122);

    private Color _currentBackColor;
    private bool _disposed;

    public SplitContainerGripManager(SplitContainer splitter, int splitterWidth = 12)
    {
        _splitter = splitter ?? throw new ArgumentNullException(nameof(splitter));
        _currentBackColor = _normalBackColor;

        _splitter.SplitterWidth = splitterWidth;
        _splitter.BackColor = _normalBackColor;
        _splitter.Cursor = Cursors.Default;

        _toolTip.SetToolTip(_splitter, "Drag up or down to resize Output Table and Graph");

        _splitter.MouseMove += Splitter_MouseMove;
        _splitter.MouseLeave += Splitter_MouseLeave;
        _splitter.Paint += Splitter_Paint;
    }

    private void Splitter_MouseMove(object? sender, MouseEventArgs e)
    {
        bool overSplitter = _splitter.SplitterRectangle.Contains(e.Location);
        _splitter.Cursor = overSplitter ? Cursors.VSplit : Cursors.Default;

        Color nextColor = overSplitter ? _hoverBackColor : _normalBackColor;
        if (_currentBackColor != nextColor)
        {
            _currentBackColor = nextColor;
            _splitter.Invalidate(_splitter.SplitterRectangle);
        }
    }

    private void Splitter_MouseLeave(object? sender, EventArgs e)
    {
        _splitter.Cursor = Cursors.Default;
        if (_currentBackColor != _normalBackColor)
        {
            _currentBackColor = _normalBackColor;
            _splitter.Invalidate(_splitter.SplitterRectangle);
        }
    }

    private void Splitter_Paint(object? sender, PaintEventArgs e)
    {
        Rectangle rect = _splitter.SplitterRectangle;
        if (rect.Width <= 0 || rect.Height <= 0)
            return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var bgBrush = new SolidBrush(_currentBackColor);
        g.FillRectangle(bgBrush, rect);

        using var borderPen = new Pen(_borderColor, 1);
        g.DrawLine(borderPen, rect.Left, rect.Top, rect.Right, rect.Top);
        g.DrawLine(borderPen, rect.Left, rect.Bottom - 1, rect.Right, rect.Bottom - 1);

        using var dotBrush = new SolidBrush(_gripDotColor);
        int centerX = rect.Left + rect.Width / 2;
        int centerY = rect.Top + rect.Height / 2;
        const int dotSize = 3;
        const int colSpacing = 8;
        const int rowSpacing = 5;

        for (int row = -1; row <= 0; row++)
        {
            int y = centerY + row * rowSpacing + (rowSpacing - dotSize) / 2;
            for (int col = -2; col <= 2; col++)
            {
                int x = centerX + col * colSpacing - dotSize / 2;
                g.FillEllipse(dotBrush, x, y, dotSize, dotSize);
            }
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _splitter.MouseMove -= Splitter_MouseMove;
        _splitter.MouseLeave -= Splitter_MouseLeave;
        _splitter.Paint -= Splitter_Paint;
        _toolTip.Dispose();
        _disposed = true;
    }
}