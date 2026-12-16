#nullable enable

namespace Kursach;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuStrip1 = new MenuStrip();
        miFile = new ToolStripMenuItem();
        miImport = new ToolStripMenuItem();
        miExport = new ToolStripMenuItem();
        miFileSeparator = new ToolStripSeparator();
        miSettings = new ToolStripMenuItem();
        miFileSeparator2 = new ToolStripSeparator();
        miExit = new ToolStripMenuItem();
        miData = new ToolStripMenuItem();
        miRefresh = new ToolStripMenuItem();
        miAdd = new ToolStripMenuItem();
        miEdit = new ToolStripMenuItem();
        miDelete = new ToolStripMenuItem();
        miView = new ToolStripMenuItem();
        miShowChart = new ToolStripMenuItem();
        miHelp = new ToolStripMenuItem();
        miAbout = new ToolStripMenuItem();
        panelFilters = new Panel();
        flowFilters = new FlowLayoutPanel();
        lblLocation = new Label();
        cbLocation = new ComboBox();
        lblType = new Label();
        cbType = new ComboBox();
        lblIndicator = new Label();
        cbIndicator = new ComboBox();
        lblYear = new Label();
        cbYear = new ComboBox();
        lblQuarter = new Label();
        cbQuarter = new ComboBox();
        btnApply = new Button();
        btnReset = new Button();
        splitContainer1 = new SplitContainer();
        bindingSource1 = new BindingSource(components);
        dgvRecords = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colLocation = new DataGridViewTextBoxColumn();
        colType = new DataGridViewTextBoxColumn();
        colYear = new DataGridViewTextBoxColumn();
        colQuarter = new DataGridViewTextBoxColumn();
        colIndicator = new DataGridViewTextBoxColumn();
        colPrice = new DataGridViewTextBoxColumn();
        tblRight = new TableLayoutPanel();
        tblAggregates = new TableLayoutPanel();
        lblAggTitle = new Label();
        lblCountTitle = new Label();
        lblCountValue = new Label();
        lblAvgTitle = new Label();
        lblAvgValue = new Label();
        lblMinTitle = new Label();
        lblMinValue = new Label();
        lblMaxTitle = new Label();
        lblMaxValue = new Label();
        lblCountryTitle = new Label();
        lblCountryValue = new Label();
        chartPanel = new Controls.ChartPanel();
        statusStrip1 = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        menuStrip1.SuspendLayout();
        panelFilters.SuspendLayout();
        flowFilters.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
        splitContainer1.Panel1.SuspendLayout();
        splitContainer1.Panel2.SuspendLayout();
        splitContainer1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
        tblRight.SuspendLayout();
        tblAggregates.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();
        //
        // menuStrip1
        //
        menuStrip1.Items.AddRange(new ToolStripItem[] { miFile, miData, miView, miHelp });
        menuStrip1.Location = new Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Size = new Size(1280, 24);
        menuStrip1.TabIndex = 0;
        //
        // miFile
        //
        miFile.DropDownItems.AddRange(new ToolStripItem[] { miImport, miExport, miFileSeparator, miSettings, miFileSeparator2, miExit });
        miFile.Name = "miFile";
        miFile.Text = "Файл";
        //
        // miImport
        //
        miImport.Name = "miImport";
        miImport.ShortcutKeys = Keys.Control | Keys.I;
        miImport.Text = "Импорт из CSV...";
        //
        // miExport
        //
        miExport.Name = "miExport";
        miExport.ShortcutKeys = Keys.Control | Keys.E;
        miExport.Text = "Экспорт выборки в CSV...";
        //
        // miFileSeparator
        //
        miFileSeparator.Name = "miFileSeparator";
        //
        // miSettings
        //
        miSettings.Name = "miSettings";
        miSettings.ShortcutKeys = Keys.Control | Keys.Oemcomma;
        miSettings.Text = "Настройки...";
        //
        // miFileSeparator2
        //
        miFileSeparator2.Name = "miFileSeparator2";
        //
        // miExit
        //
        miExit.Name = "miExit";
        miExit.ShortcutKeys = Keys.Control | Keys.Q;
        miExit.Text = "Выход";
        //
        // miData
        //
        miData.DropDownItems.AddRange(new ToolStripItem[] { miRefresh, miAdd, miEdit, miDelete });
        miData.Name = "miData";
        miData.Text = "Данные";
        //
        // miRefresh
        //
        miRefresh.Name = "miRefresh";
        miRefresh.ShortcutKeys = Keys.F5;
        miRefresh.Text = "Обновить";
        //
        // miAdd
        //
        miAdd.Name = "miAdd";
        miAdd.ShortcutKeys = Keys.Control | Keys.N;
        miAdd.Text = "Добавить запись...";
        //
        // miEdit
        //
        miEdit.Name = "miEdit";
        miEdit.ShortcutKeys = Keys.F2;
        miEdit.Text = "Изменить запись...";
        //
        // miDelete
        //
        miDelete.Name = "miDelete";
        miDelete.ShortcutKeys = Keys.Delete;
        miDelete.Text = "Удалить запись";
        //
        // miView
        //
        miView.DropDownItems.AddRange(new ToolStripItem[] { miShowChart });
        miView.Name = "miView";
        miView.Text = "Вид";
        //
        // miShowChart
        //
        miShowChart.CheckOnClick = true;
        miShowChart.Checked = true;
        miShowChart.Name = "miShowChart";
        miShowChart.Text = "Показывать график";
        //
        // miHelp
        //
        miHelp.DropDownItems.AddRange(new ToolStripItem[] { miAbout });
        miHelp.Name = "miHelp";
        miHelp.Text = "Справка";
        //
        // miAbout
        //
        miAbout.Name = "miAbout";
        miAbout.Text = "О программе";
        //
        // panelFilters
        //
        panelFilters.Controls.Add(flowFilters);
        panelFilters.Dock = DockStyle.Top;
        panelFilters.Location = new Point(0, 24);
        panelFilters.Name = "panelFilters";
        panelFilters.Padding = new Padding(6, 4, 6, 4);
        panelFilters.Size = new Size(1280, 92);
        panelFilters.TabIndex = 1;
        //
        // flowFilters
        //
        flowFilters.Controls.Add(lblLocation);
        flowFilters.Controls.Add(cbLocation);
        flowFilters.Controls.Add(lblIndicator);
        flowFilters.Controls.Add(cbIndicator);
        flowFilters.Controls.Add(lblType);
        flowFilters.Controls.Add(cbType);
        flowFilters.Controls.Add(lblYear);
        flowFilters.Controls.Add(cbYear);
        flowFilters.Controls.Add(lblQuarter);
        flowFilters.Controls.Add(cbQuarter);
        flowFilters.Controls.Add(btnApply);
        flowFilters.Controls.Add(btnReset);
        flowFilters.Dock = DockStyle.Fill;
        flowFilters.Location = new Point(6, 4);
        flowFilters.Name = "flowFilters";
        flowFilters.Padding = new Padding(4);
        flowFilters.Size = new Size(1268, 84);
        flowFilters.TabIndex = 0;
        flowFilters.WrapContents = true;
        //
        // lblLocation
        //
        lblLocation.AutoSize = true;
        lblLocation.Location = new Point(10, 12);
        lblLocation.Margin = new Padding(6, 9, 4, 0);
        lblLocation.Name = "lblLocation";
        lblLocation.Size = new Size(57, 15);
        lblLocation.TabIndex = 0;
        lblLocation.Text = "Локация:";
        //
        // cbLocation
        //
        cbLocation.DropDownStyle = ComboBoxStyle.DropDownList;
        cbLocation.FormattingEnabled = true;
        cbLocation.Location = new Point(74, 10);
        cbLocation.Margin = new Padding(0, 7, 10, 3);
        cbLocation.Name = "cbLocation";
        cbLocation.Size = new Size(220, 23);
        cbLocation.TabIndex = 1;
        //
        // lblIndicator
        //
        lblIndicator.AutoSize = true;
        lblIndicator.Location = new Point(307, 12);
        lblIndicator.Margin = new Padding(6, 9, 4, 0);
        lblIndicator.Name = "lblIndicator";
        lblIndicator.Size = new Size(70, 15);
        lblIndicator.TabIndex = 2;
        lblIndicator.Text = "Категория:";
        //
        // cbIndicator
        //
        cbIndicator.DropDownStyle = ComboBoxStyle.DropDownList;
        cbIndicator.FormattingEnabled = true;
        cbIndicator.Location = new Point(384, 10);
        cbIndicator.Margin = new Padding(0, 7, 10, 3);
        cbIndicator.Name = "cbIndicator";
        cbIndicator.Size = new Size(240, 23);
        cbIndicator.TabIndex = 3;
        //
        // lblType
        //
        lblType.AutoSize = true;
        lblType.Location = new Point(637, 12);
        lblType.Margin = new Padding(6, 9, 4, 0);
        lblType.Name = "lblType";
        lblType.Size = new Size(99, 15);
        lblType.TabIndex = 4;
        lblType.Text = "Тип пункта:";
        //
        // cbType
        //
        cbType.DropDownStyle = ComboBoxStyle.DropDownList;
        cbType.FormattingEnabled = true;
        cbType.Location = new Point(743, 10);
        cbType.Margin = new Padding(0, 7, 10, 3);
        cbType.Name = "cbType";
        cbType.Size = new Size(180, 23);
        cbType.TabIndex = 5;
        //
        // lblYear
        //
        lblYear.AutoSize = true;
        lblYear.Location = new Point(936, 12);
        lblYear.Margin = new Padding(6, 9, 4, 0);
        lblYear.Name = "lblYear";
        lblYear.Size = new Size(29, 15);
        lblYear.TabIndex = 6;
        lblYear.Text = "Год:";
        //
        // cbYear
        //
        cbYear.DropDownStyle = ComboBoxStyle.DropDownList;
        cbYear.FormattingEnabled = true;
        cbYear.Location = new Point(972, 10);
        cbYear.Margin = new Padding(0, 7, 10, 3);
        cbYear.Name = "cbYear";
        cbYear.Size = new Size(90, 23);
        cbYear.TabIndex = 7;
        //
        // lblQuarter
        //
        lblQuarter.AutoSize = true;
        lblQuarter.Location = new Point(10, 44);
        lblQuarter.Margin = new Padding(6, 9, 4, 0);
        lblQuarter.Name = "lblQuarter";
        lblQuarter.Size = new Size(55, 15);
        lblQuarter.TabIndex = 8;
        lblQuarter.Text = "Квартал:";
        //
        // cbQuarter
        //
        cbQuarter.DropDownStyle = ComboBoxStyle.DropDownList;
        cbQuarter.FormattingEnabled = true;
        cbQuarter.Location = new Point(72, 42);
        cbQuarter.Margin = new Padding(0, 7, 10, 3);
        cbQuarter.Name = "cbQuarter";
        cbQuarter.Size = new Size(150, 23);
        cbQuarter.TabIndex = 9;
        //
        // btnApply
        //
        btnApply.AutoSize = true;
        btnApply.Location = new Point(235, 40);
        btnApply.Margin = new Padding(3, 5, 6, 3);
        btnApply.Name = "btnApply";
        btnApply.Padding = new Padding(6, 2, 6, 2);
        btnApply.Size = new Size(100, 27);
        btnApply.TabIndex = 10;
        btnApply.Text = "Применить";
        btnApply.UseVisualStyleBackColor = false;
        //
        // btnReset
        //
        btnReset.AutoSize = true;
        btnReset.Location = new Point(344, 40);
        btnReset.Margin = new Padding(3, 5, 6, 3);
        btnReset.Name = "btnReset";
        btnReset.Padding = new Padding(6, 2, 6, 2);
        btnReset.Size = new Size(88, 27);
        btnReset.TabIndex = 11;
        btnReset.Text = "Сбросить";
        btnReset.UseVisualStyleBackColor = false;
        //
        // splitContainer1
        //
        splitContainer1.Dock = DockStyle.Fill;
        splitContainer1.Location = new Point(0, 116);
        splitContainer1.Name = "splitContainer1";
        splitContainer1.Panel1.Controls.Add(dgvRecords);
        splitContainer1.Panel1MinSize = 500;
        splitContainer1.Panel2.Controls.Add(tblRight);
        splitContainer1.Panel2MinSize = 360;
        splitContainer1.Size = new Size(1280, 638);
        splitContainer1.SplitterDistance = 820;
        splitContainer1.TabIndex = 2;
        //
        // dgvRecords
        //
        dgvRecords.AllowUserToAddRows = false;
        dgvRecords.AllowUserToDeleteRows = false;
        dgvRecords.AllowUserToResizeRows = false;
        dgvRecords.AutoGenerateColumns = false;
        dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        dgvRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvRecords.Columns.AddRange(new DataGridViewColumn[] { colId, colLocation, colType, colYear, colQuarter, colIndicator, colPrice });
        dgvRecords.DataSource = bindingSource1;
        dgvRecords.Dock = DockStyle.Fill;
        dgvRecords.Location = new Point(0, 0);
        dgvRecords.MultiSelect = false;
        dgvRecords.Name = "dgvRecords";
        dgvRecords.ReadOnly = true;
        dgvRecords.RowHeadersVisible = false;
        dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRecords.Size = new Size(820, 638);
        dgvRecords.TabIndex = 0;
        //
        // colId
        //
        colId.DataPropertyName = "id";
        colId.HeaderText = "ID";
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.SortMode = DataGridViewColumnSortMode.Programmatic;
        colId.Width = 55;
        //
        // colLocation
        //
        colLocation.DataPropertyName = "location";
        colLocation.HeaderText = "Локация";
        colLocation.Name = "colLocation";
        colLocation.ReadOnly = true;
        colLocation.SortMode = DataGridViewColumnSortMode.Programmatic;
        colLocation.Width = 170;
        //
        // colType
        //
        colType.DataPropertyName = "location_type";
        colType.HeaderText = "Тип";
        colType.Name = "colType";
        colType.ReadOnly = true;
        colType.SortMode = DataGridViewColumnSortMode.Programmatic;
        colType.Width = 150;
        //
        // colYear
        //
        colYear.DataPropertyName = "year";
        colYear.HeaderText = "Год";
        colYear.Name = "colYear";
        colYear.ReadOnly = true;
        colYear.SortMode = DataGridViewColumnSortMode.Programmatic;
        colYear.Width = 65;
        //
        // colQuarter
        //
        colQuarter.DataPropertyName = "quarter";
        colQuarter.HeaderText = "Квартал";
        colQuarter.Name = "colQuarter";
        colQuarter.ReadOnly = true;
        colQuarter.SortMode = DataGridViewColumnSortMode.Programmatic;
        colQuarter.Width = 75;
        //
        // colIndicator
        //
        colIndicator.DataPropertyName = "indicator";
        colIndicator.HeaderText = "Категория";
        colIndicator.Name = "colIndicator";
        colIndicator.ReadOnly = true;
        colIndicator.SortMode = DataGridViewColumnSortMode.Programmatic;
        colIndicator.Width = 190;
        //
        // colPrice
        //
        colPrice.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colPrice.DataPropertyName = "price_unit";
        colPrice.HeaderText = "Цена, руб.";
        colPrice.Name = "colPrice";
        colPrice.ReadOnly = true;
        colPrice.SortMode = DataGridViewColumnSortMode.Programmatic;
        //
        // bindingSource1
        //
        bindingSource1.AllowNew = false;
        //
        // tblRight
        //
        tblRight.ColumnCount = 1;
        tblRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblRight.Controls.Add(tblAggregates, 0, 0);
        tblRight.Controls.Add(chartPanel, 0, 1);
        tblRight.Dock = DockStyle.Fill;
        tblRight.Location = new Point(0, 0);
        tblRight.Name = "tblRight";
        tblRight.Padding = new Padding(8);
        tblRight.RowCount = 2;
        tblRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 200F));
        tblRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblRight.Size = new Size(456, 638);
        tblRight.TabIndex = 0;
        //
        // tblAggregates
        //
        tblAggregates.ColumnCount = 2;
        tblAggregates.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        tblAggregates.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        tblAggregates.Controls.Add(lblAggTitle, 0, 0);
        tblAggregates.Controls.Add(lblCountTitle, 0, 1);
        tblAggregates.Controls.Add(lblCountValue, 1, 1);
        tblAggregates.Controls.Add(lblAvgTitle, 0, 2);
        tblAggregates.Controls.Add(lblAvgValue, 1, 2);
        tblAggregates.Controls.Add(lblMinTitle, 0, 3);
        tblAggregates.Controls.Add(lblMinValue, 1, 3);
        tblAggregates.Controls.Add(lblMaxTitle, 0, 4);
        tblAggregates.Controls.Add(lblMaxValue, 1, 4);
        tblAggregates.Controls.Add(lblCountryTitle, 0, 5);
        tblAggregates.Controls.Add(lblCountryValue, 1, 5);
        tblAggregates.Dock = DockStyle.Fill;
        tblAggregates.Location = new Point(11, 11);
        tblAggregates.Name = "tblAggregates";
        tblAggregates.RowCount = 6;
        tblAggregates.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tblAggregates.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tblAggregates.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tblAggregates.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tblAggregates.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tblAggregates.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tblAggregates.Size = new Size(434, 178);
        tblAggregates.TabIndex = 0;
        //
        // lblAggTitle
        //
        lblAggTitle.AutoSize = true;
        tblAggregates.SetColumnSpan(lblAggTitle, 2);
        lblAggTitle.Dock = DockStyle.Fill;
        lblAggTitle.Location = new Point(3, 0);
        lblAggTitle.Name = "lblAggTitle";
        lblAggTitle.Size = new Size(428, 30);
        lblAggTitle.TabIndex = 0;
        lblAggTitle.Text = "Агрегированные показатели";
        lblAggTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblCountTitle
        //
        lblCountTitle.AutoSize = true;
        lblCountTitle.Dock = DockStyle.Fill;
        lblCountTitle.Location = new Point(3, 30);
        lblCountTitle.Name = "lblCountTitle";
        lblCountTitle.Size = new Size(245, 23);
        lblCountTitle.TabIndex = 1;
        lblCountTitle.Text = "Записей в выборке:";
        lblCountTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblCountValue
        //
        lblCountValue.AutoSize = true;
        lblCountValue.Dock = DockStyle.Fill;
        lblCountValue.Location = new Point(254, 30);
        lblCountValue.Name = "lblCountValue";
        lblCountValue.Size = new Size(177, 23);
        lblCountValue.TabIndex = 2;
        lblCountValue.Text = "—";
        lblCountValue.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblAvgTitle
        //
        lblAvgTitle.AutoSize = true;
        lblAvgTitle.Dock = DockStyle.Fill;
        lblAvgTitle.Location = new Point(3, 53);
        lblAvgTitle.Name = "lblAvgTitle";
        lblAvgTitle.Size = new Size(245, 23);
        lblAvgTitle.TabIndex = 3;
        lblAvgTitle.Text = "Средняя цена:";
        lblAvgTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblAvgValue
        //
        lblAvgValue.AutoSize = true;
        lblAvgValue.Dock = DockStyle.Fill;
        lblAvgValue.Location = new Point(254, 53);
        lblAvgValue.Name = "lblAvgValue";
        lblAvgValue.Size = new Size(177, 23);
        lblAvgValue.TabIndex = 4;
        lblAvgValue.Text = "—";
        lblAvgValue.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblMinTitle
        //
        lblMinTitle.AutoSize = true;
        lblMinTitle.Dock = DockStyle.Fill;
        lblMinTitle.Location = new Point(3, 76);
        lblMinTitle.Name = "lblMinTitle";
        lblMinTitle.Size = new Size(245, 23);
        lblMinTitle.TabIndex = 5;
        lblMinTitle.Text = "Минимальная цена:";
        lblMinTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblMinValue
        //
        lblMinValue.AutoSize = true;
        lblMinValue.Dock = DockStyle.Fill;
        lblMinValue.Location = new Point(254, 76);
        lblMinValue.Name = "lblMinValue";
        lblMinValue.Size = new Size(177, 23);
        lblMinValue.TabIndex = 6;
        lblMinValue.Text = "—";
        lblMinValue.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblMaxTitle
        //
        lblMaxTitle.AutoSize = true;
        lblMaxTitle.Dock = DockStyle.Fill;
        lblMaxTitle.Location = new Point(3, 99);
        lblMaxTitle.Name = "lblMaxTitle";
        lblMaxTitle.Size = new Size(245, 23);
        lblMaxTitle.TabIndex = 7;
        lblMaxTitle.Text = "Максимальная цена:";
        lblMaxTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblMaxValue
        //
        lblMaxValue.AutoSize = true;
        lblMaxValue.Dock = DockStyle.Fill;
        lblMaxValue.Location = new Point(254, 99);
        lblMaxValue.Name = "lblMaxValue";
        lblMaxValue.Size = new Size(177, 23);
        lblMaxValue.TabIndex = 8;
        lblMaxValue.Text = "—";
        lblMaxValue.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblCountryTitle
        //
        lblCountryTitle.AutoSize = true;
        lblCountryTitle.Dock = DockStyle.Fill;
        lblCountryTitle.Location = new Point(3, 122);
        lblCountryTitle.Name = "lblCountryTitle";
        lblCountryTitle.Size = new Size(245, 23);
        lblCountryTitle.TabIndex = 9;
        lblCountryTitle.Text = "Средняя по стране:";
        lblCountryTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblCountryValue
        //
        lblCountryValue.AutoSize = true;
        lblCountryValue.Dock = DockStyle.Fill;
        lblCountryValue.Location = new Point(254, 122);
        lblCountryValue.Name = "lblCountryValue";
        lblCountryValue.Size = new Size(177, 23);
        lblCountryValue.TabIndex = 10;
        lblCountryValue.Text = "—";
        lblCountryValue.TextAlign = ContentAlignment.MiddleRight;
        //
        // chartPanel
        //
        chartPanel.Dock = DockStyle.Fill;
        chartPanel.Location = new Point(11, 214);
        chartPanel.Name = "chartPanel";
        chartPanel.Size = new Size(434, 413);
        chartPanel.TabIndex = 1;
        //
        // statusStrip1
        //
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus });
        statusStrip1.Location = new Point(0, 754);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(1280, 22);
        statusStrip1.TabIndex = 3;
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(56, 17);
        lblStatus.Text = "Готово";
        //
        // MainForm
        //
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 776);
        Controls.Add(splitContainer1);
        Controls.Add(panelFilters);
        Controls.Add(statusStrip1);
        Controls.Add(menuStrip1);
        MainMenuStrip = menuStrip1;
        MinimumSize = new Size(1100, 620);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Недвижимость — анализ рынка";
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        panelFilters.ResumeLayout(false);
        flowFilters.ResumeLayout(false);
        flowFilters.PerformLayout();
        splitContainer1.Panel1.ResumeLayout(false);
        splitContainer1.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
        splitContainer1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
        tblRight.ResumeLayout(false);
        tblAggregates.ResumeLayout(false);
        tblAggregates.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip1 = null!;
    private ToolStripMenuItem miFile = null!;
    private ToolStripMenuItem miImport = null!;
    private ToolStripMenuItem miExport = null!;
    private ToolStripSeparator miFileSeparator = null!;
    private ToolStripMenuItem miSettings = null!;
    private ToolStripSeparator miFileSeparator2 = null!;
    private ToolStripMenuItem miExit = null!;
    private ToolStripMenuItem miData = null!;
    private ToolStripMenuItem miRefresh = null!;
    private ToolStripMenuItem miAdd = null!;
    private ToolStripMenuItem miEdit = null!;
    private ToolStripMenuItem miDelete = null!;
    private ToolStripMenuItem miView = null!;
    private ToolStripMenuItem miShowChart = null!;
    private ToolStripMenuItem miHelp = null!;
    private ToolStripMenuItem miAbout = null!;
    private Panel panelFilters = null!;
    private FlowLayoutPanel flowFilters = null!;
    private Label lblLocation = null!;
    private ComboBox cbLocation = null!;
    private Label lblType = null!;
    private ComboBox cbType = null!;
    private Label lblIndicator = null!;
    private ComboBox cbIndicator = null!;
    private Label lblYear = null!;
    private ComboBox cbYear = null!;
    private Label lblQuarter = null!;
    private ComboBox cbQuarter = null!;
    private Button btnApply = null!;
    private Button btnReset = null!;
    private SplitContainer splitContainer1 = null!;
    private BindingSource bindingSource1 = null!;
    private DataGridView dgvRecords = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colLocation = null!;
    private DataGridViewTextBoxColumn colType = null!;
    private DataGridViewTextBoxColumn colYear = null!;
    private DataGridViewTextBoxColumn colQuarter = null!;
    private DataGridViewTextBoxColumn colIndicator = null!;
    private DataGridViewTextBoxColumn colPrice = null!;
    private TableLayoutPanel tblRight = null!;
    private TableLayoutPanel tblAggregates = null!;
    private Label lblAggTitle = null!;
    private Label lblCountTitle = null!;
    private Label lblCountValue = null!;
    private Label lblAvgTitle = null!;
    private Label lblAvgValue = null!;
    private Label lblMinTitle = null!;
    private Label lblMinValue = null!;
    private Label lblMaxTitle = null!;
    private Label lblMaxValue = null!;
    private Label lblCountryTitle = null!;
    private Label lblCountryValue = null!;
    private Controls.ChartPanel chartPanel = null!;
    private StatusStrip statusStrip1 = null!;
    private ToolStripStatusLabel lblStatus = null!;
}
