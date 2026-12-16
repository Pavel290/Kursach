namespace Kursach;

using System.Globalization;
using System.Text;
using Kursach.Controls;
using Kursach.Core;
using Kursach.Forms;
using Kursach.Services;

public partial class MainForm : Form {
    private readonly AppSettings settings;
    private readonly CalculationAggregatedIndicators calculator = new();
    private readonly string[] palette = {
        "#2E6DB4", "#E08A3C", "#4C9F70", "#B5453B", "#7B61B5", "#C9A227", "#3B8EA5", "#8C5A3C"
    };

    private List<RealEstateObject> allRecords = new();
    private List<RealEstateObject> visibleRecords = new();
    private string sortProperty = string.Empty;
    private bool sortAscending = true;
    private Font? tableFont;
    private Font? headerFont;

    public MainForm(AppSettings settings) {
        this.settings = settings;
        InitializeComponent();
        BuildStaticFilters();
        WireEvents();
    }

    private void WireEvents() {
        Load += async (_, _) => await OnStartupAsync();

        miRefresh.Click += async (_, _) => await RunSafeAsync(LoadDataAsync);
        miImport.Click += async (_, _) => await RunSafeAsync(ImportCsvAsync);
        miExport.Click += async (_, _) => await RunSafeAsync(ExportCsvAsync);
        miSettings.Click += async (_, _) => await RunSafeAsync(OpenSettingsAsync);
        miExit.Click += (_, _) => Close();
        miAbout.Click += (_, _) => ShowAbout();

        miAdd.Click += async (_, _) => await RunSafeAsync(AddRecordAsync);
        miEdit.Click += async (_, _) => await RunSafeAsync(EditRecordAsync);
        miDelete.Click += async (_, _) => await RunSafeAsync(DeleteRecordAsync);

        miShowChart.Click += async (_, _) => {
            settings.ShowChart = miShowChart.Checked;
            settings.Save();
            ApplySettingsToUi();
            await RunSafeAsync(ApplyFiltersAsync);
        };

        btnApply.Click += async (_, _) => await RunSafeAsync(ApplyFiltersAsync);
        btnReset.Click += async (_, _) => await RunSafeAsync(ResetFiltersAsync);

        dgvRecords.CellFormatting += DgvRecords_CellFormatting;
        dgvRecords.ColumnHeaderMouseClick += DgvRecords_ColumnHeaderMouseClick;
        dgvRecords.CellDoubleClick += async (_, e) => {
            if (e.RowIndex >= 0) {
                await RunSafeAsync(EditRecordAsync);
            }
        };
    }

    private async Task OnStartupAsync() {
        ApplySettingsToUi();

        if (!settings.AutoLoadOnStart) {
            SetStatus("Данные не загружены. Нажмите «Обновить» или F5.");
            return;
        }

        await RunSafeAsync(LoadDataAsync);
    }

    private async Task RunSafeAsync(Func<Task> action) {
        try {
            Cursor = Cursors.WaitCursor;
            await action();
        }
        catch (Exception ex) {
            SetStatus("Ошибка");
            MessageBox.Show(this, "Непредвиденная ошибка: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally {
            Cursor = Cursors.Default;
        }
    }

    private void BuildStaticFilters() {
        cbQuarter.Items.Add(new ComboItem("Все кварталы", "0"));
        cbQuarter.Items.Add(new ComboItem("1 квартал", "1"));
        cbQuarter.Items.Add(new ComboItem("2 квартал", "2"));
        cbQuarter.Items.Add(new ComboItem("3 квартал", "3"));
        cbQuarter.Items.Add(new ComboItem("4 квартал", "4"));
        cbQuarter.SelectedIndex = 0;

        cbIndicator.Items.Add(new ComboItem("Все категории", "0"));
        foreach (var indicator in Catalog.Indicators) {
            cbIndicator.Items.Add(new ComboItem(indicator.Title, indicator.Code));
        }
        cbIndicator.SelectedIndex = 0;

        cbLocation.Items.Add(new ComboItem("Все локации", "0"));
        cbLocation.SelectedIndex = 0;

        cbType.Items.Add(new ComboItem("Все типы", "0"));
        cbType.SelectedIndex = 0;

        cbYear.Items.Add(new ComboItem("Все годы", "0"));
        cbYear.SelectedIndex = 0;
    }

    private async Task LoadDataAsync() {
        var (ok, configMessage) = Database.ValidateConfiguration();
        if (!ok) {
            SetStatus("Нет параметров подключения");
            MessageBox.Show(this, configMessage, "Подключение к базе данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetStatus("Загрузка данных из базы данных...");

        var (records, error) = await Database.Manager.GetAllRecordsAsync();

        if (records is null) {
            SetStatus("Данные не загружены");
            MessageBox.Show(this, error, "Ошибка базы данных",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        bool firstLoad = allRecords.Count == 0;
        allRecords = records;
        BuildDynamicFilters(firstLoad);
        await ApplyFiltersAsync();
    }

    private void BuildDynamicFilters(bool applyDefaults) {
        string locationValue = GetSelectedValue(cbLocation);
        string typeValue = GetSelectedValue(cbType);
        string yearValue = GetSelectedValue(cbYear);

        cbLocation.BeginUpdate();
        cbLocation.Items.Clear();
        cbLocation.Items.Add(new ComboItem("Все локации", "0"));
        foreach (string location in allRecords
            .Select(r => r.location)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .Distinct()
            .OrderBy(l => l, StringComparer.CurrentCulture)) {
            cbLocation.Items.Add(new ComboItem(location, location));
        }
        cbLocation.EndUpdate();
        SelectValue(cbLocation, locationValue);

        cbType.BeginUpdate();
        cbType.Items.Clear();
        cbType.Items.Add(new ComboItem("Все типы", "0"));
        foreach (string type in allRecords
            .Select(r => r.location_type)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct()
            .OrderBy(t => t, StringComparer.CurrentCulture)) {
            cbType.Items.Add(new ComboItem(type, type));
        }
        cbType.EndUpdate();
        SelectValue(cbType, typeValue);

        cbYear.BeginUpdate();
        cbYear.Items.Clear();
        cbYear.Items.Add(new ComboItem("Все годы", "0"));
        foreach (int year in allRecords
            .Select(r => r.year)
            .Distinct()
            .OrderByDescending(y => y)) {
            cbYear.Items.Add(new ComboItem(year.ToString(CultureInfo.InvariantCulture), year.ToString(CultureInfo.InvariantCulture)));
        }
        cbYear.EndUpdate();
        SelectValue(cbYear, yearValue);

        if (applyDefaults) {
            SelectValue(cbYear, settings.DefaultYear.ToString(CultureInfo.InvariantCulture));
            SelectValue(cbQuarter, settings.DefaultQuarter.ToString(CultureInfo.InvariantCulture));
        }
    }

    private static string GetSelectedValue(ComboBox combo) {
        return combo.SelectedItem is ComboItem item ? item.Value : "0";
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

    private async Task ApplyFiltersAsync() {
        string location = GetSelectedValue(cbLocation);
        string type = GetSelectedValue(cbType);
        string indicator = GetSelectedValue(cbIndicator);
        string year = GetSelectedValue(cbYear);
        string quarter = GetSelectedValue(cbQuarter);

        visibleRecords = allRecords
            .Where(r => location == "0" || r.location == location)
            .Where(r => type == "0" || r.location_type == type)
            .Where(r => indicator == "0" || r.indicator == indicator)
            .Where(r => year == "0" || r.year.ToString(CultureInfo.InvariantCulture) == year)
            .Where(r => quarter == "0" || r.quarter == quarter)
            .ToList();

        ApplySort();
        bindingSource1.DataSource = null;
        bindingSource1.DataSource = visibleRecords;
        dgvRecords.ClearSelection();

        await UpdateSummaryAsync();
        SetStatus($"Записей в выборке: {visibleRecords.Count} из {allRecords.Count}");
    }

    private async Task ResetFiltersAsync() {
        if (cbLocation.Items.Count > 0) cbLocation.SelectedIndex = 0;
        if (cbType.Items.Count > 0) cbType.SelectedIndex = 0;
        if (cbIndicator.Items.Count > 0) cbIndicator.SelectedIndex = 0;
        if (cbYear.Items.Count > 0) cbYear.SelectedIndex = 0;
        if (cbQuarter.Items.Count > 0) cbQuarter.SelectedIndex = 0;
        sortProperty = string.Empty;
        await ApplyFiltersAsync();
    }

    private void ApplySort() {
        if (string.IsNullOrEmpty(sortProperty)) {
            return;
        }

        var property = typeof(RealEstateObject).GetProperty(sortProperty);
        if (property is null) {
            return;
        }

        visibleRecords = sortAscending
            ? visibleRecords.OrderBy(r => property.GetValue(r)).ToList()
            : visibleRecords.OrderByDescending(r => property.GetValue(r)).ToList();
    }

    private async Task UpdateSummaryAsync() {
        int count = visibleRecords.Count;
        string indicatorCode = GetSelectedValue(cbIndicator);
        string unit = indicatorCode == "0" ? "руб." : Catalog.IndicatorUnit(indicatorCode);

        lblCountValue.Text = count.ToString();

        if (count == 0) {
            lblAvgValue.Text = "—";
            lblMinValue.Text = "—";
            lblMaxValue.Text = "—";
        }
        else {
            decimal average = calculator.AvagePrice(visibleRecords);
            lblAvgValue.Text = settings.FormatPrice(average) + " " + unit;
            lblMinValue.Text = settings.FormatPrice(visibleRecords.Min(r => r.price_unit)) + " " + unit;
            lblMaxValue.Text = settings.FormatPrice(visibleRecords.Max(r => r.price_unit)) + " " + unit;
        }

        UpdateChart();

        string year = GetSelectedValue(cbYear);
        string quarter = GetSelectedValue(cbQuarter);

        if (year == "0" || indicatorCode == "0") {
            lblCountryValue.Text = "выберите год и категорию";
            return;
        }

        lblCountryValue.Text = "расчёт...";
        int yearNumber = int.Parse(year, CultureInfo.InvariantCulture);
        var (countryAverage, error) = await Database.Manager.GetAveragePriceCountryAsync(yearNumber, quarter, indicatorCode);

        if (countryAverage is null) {
            lblCountryValue.Text = string.IsNullOrEmpty(error) ? "нет данных" : "ошибка";
        }
        else {
            lblCountryValue.Text = settings.FormatPrice(countryAverage.Value) + " " + Catalog.IndicatorUnit(indicatorCode);
        }
    }

    private void UpdateChart() {
        chartPanel.Visible = settings.ShowChart;
        string chartTitle = "Средняя цена по кварталам, руб.";

        if (!settings.ShowChart) {
            return;
        }

        if (visibleRecords.Count == 0) {
            chartPanel.ShowEmpty(chartTitle, "Нет данных для построения графика");
            return;
        }

        string indicatorFilter = GetSelectedValue(cbIndicator);
        var codes = visibleRecords
            .Select(r => r.indicator)
            .Distinct()
            .Where(code => indicatorFilter == "0" || code == indicatorFilter)
            .OrderBy(code => Catalog.IndicatorTitle(code), StringComparer.CurrentCulture)
            .ToList();

        var chartSeries = new List<ChartSeries>();
        int colorIndex = 0;

        foreach (string code in codes) {
            var points = visibleRecords
                .Where(r => r.indicator == code)
                .GroupBy(r => r.year * 10 + (int.TryParse(r.quarter, out int q) ? q : 0))
                .OrderBy(g => g.Key)
                .Select(g => new ChartPoint {
                    Label = $"{g.First().year} Q{g.First().quarter}",
                    Value = g.Average(r => r.price_unit)
                })
                .ToList();

            if (points.Count == 0) {
                continue;
            }

            chartSeries.Add(new ChartSeries {
                Name = Catalog.IndicatorTitle(code),
                Color = ResolveColor(colorIndex),
                Points = points
            });
            colorIndex++;
        }

        chartPanel.ShowSeries(chartTitle, chartSeries);
    }

    private Color ResolveColor(int index) {
        string hex = index == 0 ? settings.ChartColor : palette[(index) % palette.Length];
        try {
            return ColorTranslator.FromHtml(hex);
        }
        catch {
            return Color.FromArgb(0x2E, 0x6D, 0xB4);
        }
    }

    private void DgvRecords_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e) {
        if (e.ColumnIndex == colIndicator.Index && e.Value is string code) {
            e.Value = Catalog.IndicatorTitle(code);
            e.FormattingApplied = true;
        }
    }

    private async void DgvRecords_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e) {
        var column = dgvRecords.Columns[e.ColumnIndex];

        if (string.Equals(sortProperty, column.DataPropertyName, StringComparison.Ordinal)) {
            sortAscending = !sortAscending;
        }
        else {
            sortProperty = column.DataPropertyName;
            sortAscending = true;
        }

        foreach (DataGridViewColumn item in dgvRecords.Columns) {
            item.HeaderCell.SortGlyphDirection = SortOrder.None;
        }
        column.HeaderCell.SortGlyphDirection = sortAscending ? SortOrder.Ascending : SortOrder.Descending;

        await RunSafeAsync(ApplyFiltersAsync);
    }

    private RealEstateObject? SelectedRecord() {
        return dgvRecords.CurrentRow?.DataBoundItem as RealEstateObject;
    }

    private async Task AddRecordAsync() {
        using var form = new RecordEditForm(null, CollectLocations(), CollectTypes(), settings);

        if (form.ShowDialog(this) != DialogResult.OK || form.Result is null) {
            return;
        }

        var record = form.Result;
        var (ok, error) = await Database.Manager.SaveRecord(
            record.location, record.location_type, record.year, record.quarter, record.indicator, record.price_unit);

        if (!ok) {
            MessageBox.Show(this, error, "Добавление записи", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        await LoadDataAsync();
        SetStatus("Запись добавлена");
    }

    private async Task EditRecordAsync() {
        var record = SelectedRecord();

        if (record is null) {
            MessageBox.Show(this, "Выберите строку в таблице.", "Изменение записи",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new RecordEditForm(record, CollectLocations(), CollectTypes(), settings);

        if (form.ShowDialog(this) != DialogResult.OK || form.Result is null) {
            return;
        }

        var (ok, error) = await Database.Manager.ChangeRecord(record.id, form.Result);

        if (!ok) {
            MessageBox.Show(this, error, "Изменение записи", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        await LoadDataAsync();
        SetStatus("Запись изменена");
    }

    private async Task DeleteRecordAsync() {
        var record = SelectedRecord();

        if (record is null) {
            MessageBox.Show(this, "Выберите строку в таблице.", "Удаление записи",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (settings.ConfirmDelete) {
            var answer = MessageBox.Show(this,
                $"Удалить запись №{record.id}: {record.location}, {Catalog.IndicatorTitle(record.indicator)}, " +
                $"{record.year} Q{record.quarter}?",
                "Удаление записи",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) {
                return;
            }
        }

        var (ok, error) = await Database.Manager.DeleteRecordAsync(record.id);

        if (!ok) {
            MessageBox.Show(this, error, "Удаление записи", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        await LoadDataAsync();
        SetStatus("Запись удалена");
    }

    private List<string> CollectLocations() {
        return allRecords
            .Select(r => r.location)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .Distinct()
            .OrderBy(l => l, StringComparer.CurrentCulture)
            .ToList();
    }

    private List<string> CollectTypes() {
        return allRecords
            .Select(r => r.location_type)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct()
            .OrderBy(t => t, StringComparer.CurrentCulture)
            .ToList();
    }

    private async Task ImportCsvAsync() {
        using var dialog = new OpenFileDialog {
            Title = "Выберите CSV-файл с данными",
            Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*"
        };

        if (!string.IsNullOrEmpty(settings.LastCsvFolder) && Directory.Exists(settings.LastCsvFolder)) {
            dialog.InitialDirectory = settings.LastCsvFolder;
        }

        if (dialog.ShowDialog(this) != DialogResult.OK) {
            return;
        }

        settings.LastCsvFolder = Path.GetDirectoryName(dialog.FileName) ?? string.Empty;
        settings.Save();

        SetStatus($"Импорт файла {Path.GetFileName(dialog.FileName)}...");

        var loader = new Loader(dialog.FileName);
        var (ok, message) = await loader.LoadCsv();

        if (!ok) {
            SetStatus("Импорт не выполнен");
            MessageBox.Show(this, message, "Импорт CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show(this, $"Файл {Path.GetFileName(dialog.FileName)} успешно импортирован.",
            "Импорт CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);

        await LoadDataAsync();
    }

    private async Task ExportCsvAsync() {
        if (visibleRecords.Count == 0) {
            MessageBox.Show(this, "Нет данных для экспорта.", "Экспорт CSV",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog {
            Title = "Сохранить выборку",
            Filter = "CSV-файл (*.csv)|*.csv",
            FileName = "estate_export.csv"
        };

        if (!string.IsNullOrEmpty(settings.LastCsvFolder) && Directory.Exists(settings.LastCsvFolder)) {
            dialog.InitialDirectory = settings.LastCsvFolder;
        }

        if (dialog.ShowDialog(this) != DialogResult.OK) {
            return;
        }

        using var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true));
        await writer.WriteLineAsync("Локация;Тип;Год;Квартал;Категория;Цена");

        foreach (var record in visibleRecords) {
            string line = string.Join(";",
                record.location,
                record.location_type,
                record.year.ToString(CultureInfo.InvariantCulture),
                record.quarter,
                Catalog.IndicatorTitle(record.indicator),
                record.price_unit.ToString("0.##", CultureInfo.InvariantCulture));
            await writer.WriteLineAsync(line);
        }

        settings.LastCsvFolder = Path.GetDirectoryName(dialog.FileName) ?? string.Empty;
        settings.Save();

        SetStatus($"Экспортировано записей: {visibleRecords.Count}");
        MessageBox.Show(this, $"Экспортировано записей: {visibleRecords.Count}\n{dialog.FileName}",
            "Экспорт CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async Task OpenSettingsAsync() {
        using var form = new SettingsForm(settings);

        if (form.ShowDialog(this) != DialogResult.OK || form.Result is null) {
            return;
        }

        settings.CopyFrom(form.Result);
        settings.Save();
        ApplySettingsToUi();

        if (allRecords.Count > 0) {
            await ApplyFiltersAsync();
        }
    }

    private void ApplySettingsToUi() {
        miShowChart.Checked = settings.ShowChart;

        Theme.Apply(this, settings.IsDark);
        var themePalette = Theme.Get(settings.IsDark);

        chartPanel.BackFill = themePalette.Panel;
        chartPanel.TextColor = themePalette.Text;
        chartPanel.AxisColor = themePalette.Border;
        chartPanel.GridColor = Color.FromArgb(settings.IsDark ? 70 : 40, themePalette.Text);

        tableFont?.Dispose();
        headerFont?.Dispose();
        tableFont = new Font("Segoe UI", settings.TableFontSize);
        headerFont = new Font("Segoe UI", settings.TableFontSize, FontStyle.Bold);

        dgvRecords.DefaultCellStyle.Font = tableFont;
        dgvRecords.AlternatingRowsDefaultCellStyle.Font = tableFont;
        dgvRecords.ColumnHeadersDefaultCellStyle.Font = headerFont;
        dgvRecords.RowTemplate.Height = Math.Max(26, (int)(settings.TableFontSize * 2.3f));

        colId.Visible = settings.ShowIdColumn;
        colPrice.DefaultCellStyle.Format = settings.PriceFormat;
        colPrice.DefaultCellStyle.FormatProvider = AppSettings.Culture;
        colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        lblAggTitle.Font = headerFont;
        lblCountryValue.ForeColor = settings.IsDark
            ? Color.FromArgb(0x9C, 0xC3, 0xEE)
            : Color.FromArgb(0x1F, 0x4E, 0x79);

        chartPanel.Visible = settings.ShowChart;
        chartPanel.Invalidate();
    }

    private void ShowAbout() {
        MessageBox.Show(this,
            "Приложение «Недвижимость» — анализ рынка недвижимости.\n\n" +
            "Данные хранятся в базе MySQL (таблица PriceObservations).\n" +
            "Импорт выполняется из CSV-файлов, экспорт — в CSV-файл выборки.\n" +
            "График строится средствами GDI+.\n" +
            "Настройки хранятся в %APPDATA%\\Kursach\\settings.json.",
            "О программе",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void SetStatus(string text) {
        lblStatus.Text = text;
    }
}
