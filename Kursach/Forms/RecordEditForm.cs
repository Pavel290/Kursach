namespace Kursach.Forms;

using Kursach.Core;
using Kursach.Services;

public partial class RecordEditForm : Form {
    private readonly RealEstateObject? existing;
    private readonly List<string> locations;
    private readonly List<string> types;
    private readonly AppSettings settings;

    public RealEstateObject? Result { get; private set; }

    public RecordEditForm(RealEstateObject? existing, IEnumerable<string> locations, IEnumerable<string> types, AppSettings settings) {
        this.existing = existing;
        this.locations = locations.ToList();
        this.types = types.ToList();
        this.settings = settings;

        InitializeComponent();
        btnOk.Click += BtnOk_Click;
        Text = existing is null ? "Новая запись" : $"Изменение записи №{existing.id}";
    }

    protected override void OnLoad(EventArgs e) {
        base.OnLoad(e);

        Theme.Apply(this, settings.IsDark);

        cbLocation.Items.AddRange(locations.Cast<object>().ToArray());
        cbType.Items.AddRange(types.Cast<object>().ToArray());

        cbIndicator.Items.Add(new ComboItem("Не выбрано", "0"));
        foreach (var indicator in Catalog.Indicators) {
            cbIndicator.Items.Add(new ComboItem(indicator.Title, indicator.Code));
        }

        cbQuarter.Items.Add(new ComboItem("1 квартал", "1"));
        cbQuarter.Items.Add(new ComboItem("2 квартал", "2"));
        cbQuarter.Items.Add(new ComboItem("3 квартал", "3"));
        cbQuarter.Items.Add(new ComboItem("4 квартал", "4"));

        if (existing is null) {
            cbLocation.Text = locations.FirstOrDefault() ?? string.Empty;
            cbType.Text = types.FirstOrDefault() ?? string.Empty;
            cbIndicator.SelectedIndex = 1;
            numYear.Value = ClampYear(settings.DefaultYear);
            cbQuarter.SelectedIndex = settings.DefaultQuarter is >= 1 and <= 4
                ? settings.DefaultQuarter - 1
                : 0;
            numPrice.Value = 0m;
        }
        else {
            cbLocation.Text = existing.location;
            cbType.Text = existing.location_type;
            SelectIndicator(existing.indicator);
            numYear.Value = ClampYear(existing.year);
            SelectQuarter(existing.quarter);
            numPrice.Value = Math.Min(Math.Max(existing.price_unit, numPrice.Minimum), numPrice.Maximum);
        }

        ActiveControl = cbLocation;
    }

    private decimal ClampYear(int year) {
        return Math.Min(Math.Max(year, 2000), 2100);
    }

    private void SelectIndicator(string code) {
        for (int i = 0; i < cbIndicator.Items.Count; i++) {
            if (cbIndicator.Items[i] is ComboItem item && item.Value == code) {
                cbIndicator.SelectedIndex = i;
                return;
            }
        }
        cbIndicator.SelectedIndex = 0;
    }

    private void SelectQuarter(string quarter) {
        for (int i = 0; i < cbQuarter.Items.Count; i++) {
            if (cbQuarter.Items[i] is ComboItem item && item.Value == quarter) {
                cbQuarter.SelectedIndex = i;
                return;
            }
        }
        cbQuarter.SelectedIndex = 0;
    }

    private void BtnOk_Click(object? sender, EventArgs e) {
        string location = cbLocation.Text.Trim();
        if (location.Length == 0) {
            Fail("Укажите локацию.", cbLocation);
            return;
        }

        string type = cbType.Text.Trim();
        if (type.Length == 0) {
            Fail("Укажите тип населённого пункта.", cbType);
            return;
        }

        string indicator = cbIndicator.SelectedItem is ComboItem indicatorItem ? indicatorItem.Value : "0";
        if (indicator == "0") {
            Fail("Выберите категорию недвижимости.", cbIndicator);
            return;
        }

        string quarter = cbQuarter.SelectedItem is ComboItem quarterItem ? quarterItem.Value : "1";
        decimal price = Math.Round(numPrice.Value, 2);

        if (price <= 0m) {
            Fail("Цена должна быть больше нуля.", numPrice);
            return;
        }

        Result = new RealEstateObject {
            id = existing?.id ?? 0,
            location = location,
            location_type = type,
            year = (int)numYear.Value,
            quarter = quarter,
            indicator = indicator,
            price_unit = price
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private void Fail(string message, Control focus) {
        MessageBox.Show(this, message, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        focus.Focus();
    }
}
