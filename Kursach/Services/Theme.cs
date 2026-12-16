namespace Kursach.Services;

public static class Theme {
    public sealed record Palette(
        Color Form,
        Color Panel,
        Color Text,
        Color Grid,
        Color GridAlt,
        Color Header,
        Color Border,
        Color Input,
        Color Selection);

    public static readonly Palette Light = new(
        Form: Color.FromArgb(0xF3, 0xF5, 0xF9),
        Panel: Color.White,
        Text: Color.FromArgb(0x1E, 0x1E, 0x1E),
        Grid: Color.White,
        GridAlt: Color.FromArgb(0xF2, 0xF6, 0xFB),
        Header: Color.FromArgb(0xE2, 0xE9, 0xF3),
        Border: Color.FromArgb(0xC9, 0xD4, 0xE2),
        Input: Color.White,
        Selection: Color.FromArgb(0xCF, 0xE0, 0xF5));

    public static readonly Palette Dark = new(
        Form: Color.FromArgb(0x1E, 0x1F, 0x22),
        Panel: Color.FromArgb(0x2B, 0x2D, 0x31),
        Text: Color.FromArgb(0xE6, 0xE6, 0xE6),
        Grid: Color.FromArgb(0x2B, 0x2D, 0x31),
        GridAlt: Color.FromArgb(0x33, 0x36, 0x3B),
        Header: Color.FromArgb(0x3A, 0x3D, 0x44),
        Border: Color.FromArgb(0x44, 0x47, 0x4E),
        Input: Color.FromArgb(0x33, 0x36, 0x3B),
        Selection: Color.FromArgb(0x3E, 0x5A, 0x7A));

    public static Palette Get(bool dark) => dark ? Dark : Light;

    public static void Apply(Control root, bool dark) {
        var palette = Get(dark);
        ApplyTo(root, dark, palette);
    }

    private static void ApplyTo(Control control, bool dark, Palette palette) {
        switch (control) {
            case Form form:
                form.BackColor = palette.Form;
                form.ForeColor = palette.Text;
                break;

            case DataGridView grid:
                grid.BackgroundColor = palette.Grid;
                grid.GridColor = palette.Border;
                grid.EnableHeadersVisualStyles = false;
                grid.DefaultCellStyle.BackColor = palette.Grid;
                grid.DefaultCellStyle.ForeColor = palette.Text;
                grid.DefaultCellStyle.SelectionBackColor = palette.Selection;
                grid.DefaultCellStyle.SelectionForeColor = palette.Text;
                grid.AlternatingRowsDefaultCellStyle.BackColor = palette.GridAlt;
                grid.AlternatingRowsDefaultCellStyle.ForeColor = palette.Text;
                grid.ColumnHeadersDefaultCellStyle.BackColor = palette.Header;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = palette.Text;
                grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = palette.Header;
                grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = palette.Text;
                grid.RowHeadersDefaultCellStyle.BackColor = palette.Header;
                grid.RowHeadersDefaultCellStyle.ForeColor = palette.Text;
                break;

            case SplitContainer split:
                split.BackColor = palette.Border;
                split.Panel1.BackColor = palette.Form;
                split.Panel2.BackColor = palette.Panel;
                break;

            case NumericUpDown numeric:
                numeric.BackColor = palette.Input;
                numeric.ForeColor = palette.Text;
                break;

            case TextBox or ComboBox or DateTimePicker or ListBox or MaskedTextBox:
                control.BackColor = palette.Input;
                control.ForeColor = palette.Text;
                break;

            case Button button:
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = palette.Border;
                button.BackColor = palette.Panel;
                button.ForeColor = palette.Text;
                break;

            case Label or CheckBox or RadioButton or LinkLabel:
                control.BackColor = Color.Transparent;
                control.ForeColor = palette.Text;
                break;

            case Panel or GroupBox or TableLayoutPanel or FlowLayoutPanel:
                control.BackColor = palette.Panel;
                control.ForeColor = palette.Text;
                break;

            case StatusStrip or MenuStrip or ToolStrip:
                control.BackColor = palette.Header;
                control.ForeColor = palette.Text;
                ApplyToStrip(control as ToolStrip, palette);
                break;

            default:
                if (control is not Form) {
                    control.ForeColor = palette.Text;
                }
                break;
        }

        foreach (Control child in control.Controls) {
            ApplyTo(child, dark, palette);
        }
    }

    private static void ApplyToStrip(ToolStrip? strip, Palette palette) {
        if (strip is null) {
            return;
        }

        foreach (ToolStripItem item in strip.Items) {
            item.BackColor = palette.Header;
            item.ForeColor = palette.Text;

            if (item is ToolStripDropDownItem dropDown) {
                dropDown.DropDown.BackColor = palette.Panel;
                dropDown.DropDown.ForeColor = palette.Text;

                foreach (ToolStripItem sub in dropDown.DropDownItems) {
                    sub.BackColor = palette.Panel;
                    sub.ForeColor = palette.Text;
                }
            }
        }
    }
}
