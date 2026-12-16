namespace Kursach.Controls;

using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

public sealed class ChartPoint {
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public sealed class ChartSeries {
    public string Name { get; set; } = string.Empty;
    public Color Color { get; set; } = Color.SteelBlue;
    public List<ChartPoint> Points { get; set; } = new();
}

public class ChartPanel : Control {
    private readonly List<ChartSeries> series = new();
    private readonly List<string> labels = new();
    private string title = string.Empty;
    private string emptyText = "Нет данных для построения графика";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BackFill { get; set; } = Color.White;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color TextColor { get; set; } = Color.FromArgb(0x1E, 0x1E, 0x1E);
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color AxisColor { get; set; } = Color.FromArgb(0x8A, 0x93, 0xA0);
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color GridColor { get; set; } = Color.FromArgb(0xDD, 0xE3, 0xEC);

    public ChartPanel() {
        DoubleBuffered = true;
        ResizeRedraw = true;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    public void ShowSeries(string chartTitle, IEnumerable<ChartSeries> chartSeries) {
        title = chartTitle;
        series.Clear();
        labels.Clear();

        foreach (var item in chartSeries) {
            if (item.Points.Count == 0) {
                continue;
            }
            series.Add(item);
            foreach (var point in item.Points) {
                if (!labels.Contains(point.Label)) {
                    labels.Add(point.Label);
                }
            }
        }

        labels.Sort(CompareLabels);
        Invalidate();
    }

    public void ShowEmpty(string chartTitle, string message) {
        title = chartTitle;
        emptyText = message;
        series.Clear();
        labels.Clear();
        Invalidate();
    }

    private static int CompareLabels(string left, string right) {
        return ParseLabel(left).CompareTo(ParseLabel(right));
    }

    private static int ParseLabel(string label) {
        var parts = label.Split('Q');
        if (parts.Length == 2
            && int.TryParse(parts[0].Trim(), out int year)
            && int.TryParse(parts[1].Trim(), out int quarter)) {
            return year * 10 + quarter;
        }
        return 0;
    }

    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.Clear(BackFill);

        using var titleFont = new Font("Segoe UI", 10f, FontStyle.Bold);
        using var textFont = new Font("Segoe UI", 8.5f);
        using var textBrush = new SolidBrush(TextColor);
        using var axisPen = new Pen(AxisColor, 1f);
        using var gridPen = new Pen(GridColor, 1f) { DashStyle = DashStyle.Dot };

        g.DrawString(title, titleFont, textBrush, new RectangleF(10, 6, Math.Max(10, Width - 20), 24));

        if (series.Count == 0 || labels.Count == 0) {
            using var emptyFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(emptyText, textFont, textBrush, new RectangleF(0, 0, Width, Height), emptyFormat);
            return;
        }

        float left = 74f;
        float right = 16f;
        float top = 40f;
        float bottom = 58f;
        var plot = new RectangleF(left, top, Width - left - right, Height - top - bottom);

        if (plot.Width < 40f || plot.Height < 40f) {
            return;
        }

        decimal min = decimal.MaxValue;
        decimal max = decimal.MinValue;
        foreach (var item in series) {
            foreach (var point in item.Points) {
                min = Math.Min(min, point.Value);
                max = Math.Max(max, point.Value);
            }
        }

        if (min == max) {
            if (min == 0m) {
                max = 1m;
            }
            else {
                decimal delta = Math.Abs(min) * 0.1m;
                max = max + delta;
                min = Math.Max(0m, min - delta);
            }
        }
        else {
            decimal padding = (max - min) * 0.08m;
            max += padding;
            min = Math.Max(0m, min - padding);
        }

        decimal range = max - min;
        if (range <= 0m) {
            range = 1m;
        }

        const int ticks = 5;
        for (int i = 0; i <= ticks; i++) {
            decimal value = min + range * i / ticks;
            float y = plot.Bottom - (float)((value - min) / range) * plot.Height;
            g.DrawLine(gridPen, plot.Left, y, plot.Right, y);

            string text = decimal.Round(value, 0).ToString("N0");
            SizeF size = g.MeasureString(text, textFont);
            g.DrawString(text, textFont, textBrush, plot.Left - size.Width - 6f, y - size.Height / 2f);
        }

        g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
        g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

        int count = labels.Count;
        int step = count > 12 ? 2 : 1;

        for (int i = 0; i < count; i += step) {
            float x = GetX(i, count, plot);

            GraphicsState state = g.Save();
            g.TranslateTransform(x, plot.Bottom + 6f);
            g.RotateTransform(-45f);
            g.DrawString(labels[i], textFont, textBrush, -4f, 0f);
            g.Restore(state);
        }

        foreach (var item in series) {
            var points = new List<PointF>();

            foreach (var point in item.Points) {
                int index = labels.IndexOf(point.Label);
                if (index < 0) {
                    continue;
                }

                float x = GetX(index, count, plot);
                float y = plot.Bottom - (float)((point.Value - min) / range) * plot.Height;
                points.Add(new PointF(x, y));
            }

            if (points.Count == 0) {
                continue;
            }

            points.Sort((a, b) => a.X.CompareTo(b.X));

            using var pen = new Pen(item.Color, 2f);
            using var brush = new SolidBrush(item.Color);

            if (points.Count > 1) {
                g.DrawLines(pen, points.ToArray());
            }

            foreach (var point in points) {
                g.FillEllipse(brush, point.X - 3.5f, point.Y - 3.5f, 7f, 7f);
            }
        }

        DrawLegend(g, textFont, textBrush);
    }

    private static float GetX(int index, int count, RectangleF plot) {
        if (count <= 1) {
            return plot.Left + plot.Width / 2f;
        }
        return plot.Left + (float)index / (count - 1) * plot.Width;
    }

    private void DrawLegend(Graphics g, Font font, Brush textBrush) {
        if (series.Count <= 1) {
            return;
        }

        float width = 0f;
        foreach (var item in series) {
            width += 16f + g.MeasureString(item.Name, font).Width + 12f;
        }

        float startX = Math.Max(10f, Width - 14f - width);
        float y = 10f;

        foreach (var item in series) {
            using var brush = new SolidBrush(item.Color);
            g.FillRectangle(brush, startX, y + 3f, 10f, 10f);
            g.DrawString(item.Name, font, textBrush, startX + 14f, y);
            startX += 16f + g.MeasureString(item.Name, font).Width + 12f;
        }
    }
}
