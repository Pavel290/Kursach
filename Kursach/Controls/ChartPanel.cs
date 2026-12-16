namespace Kursach.Controls;

using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;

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
    private const float Edge = 12f;
    private const float LegendRowHeight = 16f;
    private const float LegendSwatch = 9f;
    private const float LegendSwatchGap = 5f;
    private const float LegendItemGap = 14f;
    private const float LabelGap = 8f;

    private static readonly CultureInfo NumberCulture = CultureInfo.GetCultureInfo("ru-RU");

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
        using var legendFont = new Font("Segoe UI", 8f);
        using var axisFont = new Font("Segoe UI", 8f);
        using var textBrush = new SolidBrush(TextColor);
        using var axisPen = new Pen(AxisColor, 1f);
        using var gridPen = new Pen(GridColor, 1f) { DashStyle = DashStyle.Dot };

        float top = Edge;

        if (!string.IsNullOrEmpty(title)) {
            using var titleFormat = new StringFormat {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap,
                LineAlignment = StringAlignment.Center
            };
            float titleHeight = titleFont.GetHeight(g);
            g.DrawString(title, titleFont, textBrush,
                new RectangleF(Edge, top, Math.Max(10f, Width - Edge * 2f), titleHeight), titleFormat);
            top += titleHeight + 2f;
        }

        if (series.Count == 0 || labels.Count == 0) {
            using var center = new StringFormat {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(emptyText, legendFont, textBrush, new RectangleF(0, 0, Width, Height), center);
            return;
        }

        if (series.Count > 1) {
            top = DrawLegend(g, legendFont, textBrush, Edge, top);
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
                max += delta;
                min = Math.Max(0m, min - delta);
            }
        }
        else {
            decimal paddingValue = (max - min) * 0.08m;
            max += paddingValue;
            min = Math.Max(0m, min - paddingValue);
        }

        decimal range = max - min;
        if (range <= 0m) {
            range = 1m;
        }

        const int yTicks = 5;
        var yValues = new List<decimal>();
        float maxYLabelWidth = 0f;

        for (int i = 0; i <= yTicks; i++) {
            decimal value = min + range * i / yTicks;
            yValues.Add(value);
            float width = g.MeasureString(FormatNumber(value), axisFont).Width;
            maxYLabelWidth = Math.Max(maxYLabelWidth, width);
        }

        float left = maxYLabelWidth + 16f;
        float right = 16f;
        float plotTop = top + 10f;
        float plotWidth = Math.Max(10f, Width - left - right);

        float labelHeight = axisFont.GetHeight(g);
        int count = labels.Count;
        int maxTicks = Math.Max(2, (int)(plotWidth / 62f));
        int step = Math.Max(1, (int)Math.Ceiling(count / (double)maxTicks));

        var tickIndices = new List<int>();
        for (int i = 0; i < count; i += step) {
            tickIndices.Add(i);
        }
        int lastIndex = count - 1;
        if (tickIndices[^1] != lastIndex && lastIndex - tickIndices[^1] > step / 2) {
            tickIndices.Add(lastIndex);
        }

        float maxLabelWidth = 0f;
        foreach (int index in tickIndices) {
            maxLabelWidth = Math.Max(maxLabelWidth, g.MeasureString(labels[index], axisFont).Width);
        }

        float diagonal = (maxLabelWidth + labelHeight) * 0.7071f;
        float bottom = LabelGap + diagonal + 10f;
        bottom = Math.Min(bottom, Height * 0.4f);

        var plot = new RectangleF(left, plotTop, plotWidth, Height - plotTop - bottom);

        if (plot.Width < 40f || plot.Height < 40f) {
            return;
        }

        using var yFormat = new StringFormat {
            Alignment = StringAlignment.Far,
            LineAlignment = StringAlignment.Center
        };

        for (int i = 0; i < yValues.Count; i++) {
            float y = plot.Bottom - (float)((yValues[i] - min) / range) * plot.Height;
            g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
            g.DrawString(FormatNumber(yValues[i]), axisFont, textBrush,
                new RectangleF(Edge, y - 10f, plot.Left - Edge - 6f, 20f), yFormat);
        }

        g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
        g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

        using var xFormat = new StringFormat {
            Alignment = StringAlignment.Far,
            LineAlignment = StringAlignment.Near,
            FormatFlags = StringFormatFlags.NoWrap
        };

        foreach (int index in tickIndices) {
            string text = labels[index];
            float textWidth = g.MeasureString(text, axisFont).Width;
            float x = GetX(index, count, plot);
            float minimumAnchor = 2f + (textWidth + labelHeight) * 0.7071f;
            float anchorX = Math.Max(x, minimumAnchor);

            GraphicsState state = g.Save();
            g.TranslateTransform(anchorX, plot.Bottom + LabelGap);
            g.RotateTransform(-45f);
            g.DrawString(text, axisFont, textBrush,
                new RectangleF(-textWidth - 2f, 0f, textWidth + 2f, labelHeight + 2f), xFormat);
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
    }

    private float DrawLegend(Graphics g, Font font, Brush brush, float left, float startY) {
        float maxRight = Width - Edge;
        float available = Math.Max(40f, maxRight - left);
        float x = left;
        float y = startY;

        using var itemFormat = new StringFormat {
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap,
            LineAlignment = StringAlignment.Center
        };

        foreach (var item in series) {
            float maxTextWidth = available - LegendSwatch - LegendSwatchGap;
            float textWidth = Math.Min(g.MeasureString(item.Name, font).Width, maxTextWidth);
            float itemWidth = LegendSwatch + LegendSwatchGap + textWidth;

            if (x > left && x + itemWidth > maxRight) {
                x = left;
                y += LegendRowHeight;
            }

            using var colorBrush = new SolidBrush(item.Color);
            g.FillRectangle(colorBrush, x, y + (LegendRowHeight - LegendSwatch) / 2f, LegendSwatch, LegendSwatch);
            g.DrawString(item.Name, font, brush,
                new RectangleF(x + LegendSwatch + LegendSwatchGap, y, textWidth + 2f, LegendRowHeight), itemFormat);

            x += itemWidth + LegendItemGap;
        }

        return y + LegendRowHeight;
    }

    private static string FormatNumber(decimal value) {
        return decimal.Round(value, 0).ToString("N0", NumberCulture);
    }

    private static float GetX(int index, int count, RectangleF plot) {
        if (count <= 1) {
            return plot.Left + plot.Width / 2f;
        }
        return plot.Left + (float)index / (count - 1) * plot.Width;
    }
}
