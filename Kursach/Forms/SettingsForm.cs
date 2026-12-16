namespace Kursach.Forms;

using Kursach.Services;

public partial class SettingsForm : Form {
    private readonly AppSettings draft;

    public AppSettings? Result { get; private set; }

    public SettingsForm(AppSettings current) {
        draft = current.Clone();
        InitializeComponent();
        btnOk.Click += BtnOk_Click;
        btnChartColor.Click += BtnChartColor_Click;
        btnDefault.Click += BtnDefault_Click;
    }

    protected override void OnLoad(EventArgs e) {
        base.OnLoad(e);

        cbTheme.Items.Add(new ComboItem("Светлая", "light"));
        cbTheme.Items.Add(new ComboItem("Тёмная", "dark"));

        cbDefaultQuarter.Items.Add(new ComboItem("Все кварталы", "0"));
        cbDefaultQuarter.Items.Add(new ComboItem("1 квартал", "1"));
        cbDefaultQuarter.Items.Add(new ComboItem("2 квартал", "2"));
        cbDefaultQuarter.Items.Add(new ComboItem("3 квартал", "3"));
        cbDefaultQuarter.Items.Add(new ComboItem("4 квартал", "4"));

        Theme.Apply(this, draft.IsDark);
        LoadDraft();
    }

    private void LoadDraft() {
        SelectValue(cbTheme, draft.IsDark ? "dark" : "light");
        numFontSize.Value = Math.Min(Math.Max((decimal)draft.TableFontSize, numFontSize.Minimum), numFontSize.Maximum);
        numDecimals.Value = Math.Min(Math.Max(draft.DecimalPlaces, 0), 3);
        chkThousands.Checked = draft.UseThousandsSeparator;
        chkShowId.Checked = draft.ShowIdColumn;
        chkConfirmDelete.Checked = draft.ConfirmDelete;
        chkShowChart.Checked = draft.ShowChart;
        chkAutoLoad.Checked = draft.AutoLoadOnStart;
        numDefaultYear.Value = Math.Min(Math.Max(draft.DefaultYear, 2000), 2100);
        SelectValue(cbDefaultQuarter, draft.DefaultQuarter.ToString());
        panelColor.BackColor = draft.ChartColorValue;
    }

    private void SaveDraft() {
        draft.Theme = cbTheme.SelectedItem is ComboItem theme ? theme.Value : "light";
        draft.TableFontSize = (float)numFontSize.Value;
        draft.DecimalPlaces = (int)numDecimals.Value;
        draft.UseThousandsSeparator = chkThousands.Checked;
        draft.ShowIdColumn = chkShowId.Checked;
        draft.ConfirmDelete = chkConfirmDelete.Checked;
        draft.ShowChart = chkShowChart.Checked;
        draft.AutoLoadOnStart = chkAutoLoad.Checked;
        draft.DefaultYear = (int)numDefaultYear.Value;
        draft.DefaultQuarter = cbDefaultQuarter.SelectedItem is ComboItem quarter
            ? int.Parse(quarter.Value)
            : 0;
        draft.ChartColor = ColorTranslator.ToHtml(panelColor.BackColor);
    }

    private static void SelectValue(ComboBox combo, string value) {
        for (int i = 0; i < combo.Items.Count; i++) {
            if (combo.Items[i] is ComboItem item && item.Value == value) {
                combo.SelectedIndex = i;
                return;
            }
        }
        if (combo.Items.Count > 0) {
            combo.SelectedIndex = 0;
        }
    }

    private void BtnChartColor_Click(object? sender, EventArgs e) {
        using var dialog = new ColorDialog {
            Color = panelColor.BackColor,
            FullOpen = true,
            AnyColor = true
        };

        if (dialog.ShowDialog(this) == DialogResult.OK) {
            panelColor.BackColor = dialog.Color;
            SaveDraft();
        }
    }

    private void BtnDefault_Click(object? sender, EventArgs e) {
        string csvFolder = draft.LastCsvFolder;
        draft.CopyFrom(new AppSettings());
        draft.LastCsvFolder = csvFolder;
        Theme.Apply(this, draft.IsDark);
        LoadDraft();
    }

    private void BtnOk_Click(object? sender, EventArgs e) {
        SaveDraft();
        Result = draft;
        DialogResult = DialogResult.OK;
        Close();
    }
}
