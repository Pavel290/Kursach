#nullable enable

namespace Kursach.Forms;

partial class SettingsForm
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
        lblTheme = new Label();
        cbTheme = new ComboBox();
        lblFontSize = new Label();
        numFontSize = new NumericUpDown();
        lblDecimals = new Label();
        numDecimals = new NumericUpDown();
        chkThousands = new CheckBox();
        chkShowId = new CheckBox();
        chkConfirmDelete = new CheckBox();
        chkShowChart = new CheckBox();
        chkAutoLoad = new CheckBox();
        lblDefaultYear = new Label();
        numDefaultYear = new NumericUpDown();
        lblDefaultQuarter = new Label();
        cbDefaultQuarter = new ComboBox();
        lblChartColor = new Label();
        btnChartColor = new Button();
        panelColor = new Panel();
        btnOk = new Button();
        btnCancel = new Button();
        btnDefault = new Button();
        ((System.ComponentModel.ISupportInitialize)numFontSize).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numDecimals).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numDefaultYear).BeginInit();
        SuspendLayout();
        //
        // lblTheme
        //
        lblTheme.AutoSize = true;
        lblTheme.Location = new Point(18, 22);
        lblTheme.Name = "lblTheme";
        lblTheme.Size = new Size(92, 15);
        lblTheme.TabIndex = 0;
        lblTheme.Text = "Тема оформления:";
        //
        // cbTheme
        //
        cbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
        cbTheme.FormattingEnabled = true;
        cbTheme.Location = new Point(230, 18);
        cbTheme.Name = "cbTheme";
        cbTheme.Size = new Size(200, 23);
        cbTheme.TabIndex = 1;
        //
        // lblFontSize
        //
        lblFontSize.AutoSize = true;
        lblFontSize.Location = new Point(18, 58);
        lblFontSize.Name = "lblFontSize";
        lblFontSize.Size = new Size(120, 15);
        lblFontSize.TabIndex = 2;
        lblFontSize.Text = "Размер шрифта таблицы:";
        //
        // numFontSize
        //
        numFontSize.DecimalPlaces = 1;
        numFontSize.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        numFontSize.Location = new Point(230, 54);
        numFontSize.Maximum = new decimal(new int[] { 18, 0, 0, 0 });
        numFontSize.Minimum = new decimal(new int[] { 7, 0, 0, 0 });
        numFontSize.Name = "numFontSize";
        numFontSize.Size = new Size(90, 23);
        numFontSize.TabIndex = 3;
        numFontSize.Value = new decimal(new int[] { 10, 0, 0, 0 });
        //
        // lblDecimals
        //
        lblDecimals.AutoSize = true;
        lblDecimals.Location = new Point(18, 94);
        lblDecimals.Name = "lblDecimals";
        lblDecimals.Size = new Size(160, 15);
        lblDecimals.TabIndex = 4;
        lblDecimals.Text = "Знаков после запятой в цене:";
        //
        // numDecimals
        //
        numDecimals.Location = new Point(230, 90);
        numDecimals.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
        numDecimals.Name = "numDecimals";
        numDecimals.Size = new Size(90, 23);
        numDecimals.TabIndex = 5;
        //
        // chkThousands
        //
        chkThousands.AutoSize = true;
        chkThousands.Location = new Point(230, 124);
        chkThousands.Name = "chkThousands";
        chkThousands.Size = new Size(220, 19);
        chkThousands.TabIndex = 6;
        chkThousands.Text = "Разделять разряды цены пробелом";
        chkThousands.UseVisualStyleBackColor = false;
        //
        // chkShowId
        //
        chkShowId.AutoSize = true;
        chkShowId.Location = new Point(230, 150);
        chkShowId.Name = "chkShowId";
        chkShowId.Size = new Size(200, 19);
        chkShowId.TabIndex = 7;
        chkShowId.Text = "Показывать столбец ID";
        chkShowId.UseVisualStyleBackColor = false;
        //
        // chkConfirmDelete
        //
        chkConfirmDelete.AutoSize = true;
        chkConfirmDelete.Location = new Point(230, 176);
        chkConfirmDelete.Name = "chkConfirmDelete";
        chkConfirmDelete.Size = new Size(220, 19);
        chkConfirmDelete.TabIndex = 8;
        chkConfirmDelete.Text = "Спрашивать подтверждение удаления";
        chkConfirmDelete.UseVisualStyleBackColor = false;
        //
        // chkShowChart
        //
        chkShowChart.AutoSize = true;
        chkShowChart.Location = new Point(230, 202);
        chkShowChart.Name = "chkShowChart";
        chkShowChart.Size = new Size(190, 19);
        chkShowChart.TabIndex = 9;
        chkShowChart.Text = "Показывать график цены";
        chkShowChart.UseVisualStyleBackColor = false;
        //
        // chkAutoLoad
        //
        chkAutoLoad.AutoSize = true;
        chkAutoLoad.Location = new Point(230, 228);
        chkAutoLoad.Name = "chkAutoLoad";
        chkAutoLoad.Size = new Size(220, 19);
        chkAutoLoad.TabIndex = 10;
        chkAutoLoad.Text = "Загружать данные при запуске";
        chkAutoLoad.UseVisualStyleBackColor = false;
        //
        // lblDefaultYear
        //
        lblDefaultYear.AutoSize = true;
        lblDefaultYear.Location = new Point(18, 264);
        lblDefaultYear.Name = "lblDefaultYear";
        lblDefaultYear.Size = new Size(150, 15);
        lblDefaultYear.TabIndex = 11;
        lblDefaultYear.Text = "Год фильтра по умолчанию:";
        //
        // numDefaultYear
        //
        numDefaultYear.Location = new Point(230, 260);
        numDefaultYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
        numDefaultYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
        numDefaultYear.Name = "numDefaultYear";
        numDefaultYear.Size = new Size(90, 23);
        numDefaultYear.TabIndex = 12;
        numDefaultYear.Value = new decimal(new int[] { 2025, 0, 0, 0 });
        //
        // lblDefaultQuarter
        //
        lblDefaultQuarter.AutoSize = true;
        lblDefaultQuarter.Location = new Point(18, 300);
        lblDefaultQuarter.Name = "lblDefaultQuarter";
        lblDefaultQuarter.Size = new Size(160, 15);
        lblDefaultQuarter.TabIndex = 13;
        lblDefaultQuarter.Text = "Квартал фильтра по умолчанию:";
        //
        // cbDefaultQuarter
        //
        cbDefaultQuarter.DropDownStyle = ComboBoxStyle.DropDownList;
        cbDefaultQuarter.FormattingEnabled = true;
        cbDefaultQuarter.Location = new Point(230, 296);
        cbDefaultQuarter.Name = "cbDefaultQuarter";
        cbDefaultQuarter.Size = new Size(150, 23);
        cbDefaultQuarter.TabIndex = 14;
        //
        // lblChartColor
        //
        lblChartColor.AutoSize = true;
        lblChartColor.Location = new Point(18, 336);
        lblChartColor.Name = "lblChartColor";
        lblChartColor.Size = new Size(130, 15);
        lblChartColor.TabIndex = 15;
        lblChartColor.Text = "Цвет линий графика:";
        //
        // btnChartColor
        //
        btnChartColor.Location = new Point(230, 332);
        btnChartColor.Name = "btnChartColor";
        btnChartColor.Size = new Size(120, 28);
        btnChartColor.TabIndex = 16;
        btnChartColor.Text = "Выбрать цвет...";
        btnChartColor.UseVisualStyleBackColor = false;
        //
        // panelColor
        //
        panelColor.BorderStyle = BorderStyle.FixedSingle;
        panelColor.Location = new Point(360, 332);
        panelColor.Name = "panelColor";
        panelColor.Size = new Size(70, 28);
        panelColor.TabIndex = 17;
        //
        // btnOk
        //
        btnOk.Location = new Point(250, 388);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(92, 30);
        btnOk.TabIndex = 19;
        btnOk.Text = "Сохранить";
        btnOk.UseVisualStyleBackColor = false;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(348, 388);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(92, 30);
        btnCancel.TabIndex = 20;
        btnCancel.Text = "Отмена";
        btnCancel.UseVisualStyleBackColor = false;
        //
        // btnDefault
        //
        btnDefault.Location = new Point(18, 388);
        btnDefault.Name = "btnDefault";
        btnDefault.Size = new Size(140, 30);
        btnDefault.TabIndex = 18;
        btnDefault.Text = "По умолчанию";
        btnDefault.UseVisualStyleBackColor = false;
        //
        // SettingsForm
        //
        AcceptButton = btnOk;
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(460, 436);
        Controls.Add(btnDefault);
        Controls.Add(btnCancel);
        Controls.Add(btnOk);
        Controls.Add(panelColor);
        Controls.Add(btnChartColor);
        Controls.Add(lblChartColor);
        Controls.Add(cbDefaultQuarter);
        Controls.Add(lblDefaultQuarter);
        Controls.Add(numDefaultYear);
        Controls.Add(lblDefaultYear);
        Controls.Add(chkAutoLoad);
        Controls.Add(chkShowChart);
        Controls.Add(chkConfirmDelete);
        Controls.Add(chkShowId);
        Controls.Add(chkThousands);
        Controls.Add(numDecimals);
        Controls.Add(lblDecimals);
        Controls.Add(numFontSize);
        Controls.Add(lblFontSize);
        Controls.Add(cbTheme);
        Controls.Add(lblTheme);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SettingsForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Пользовательские настройки";
        ((System.ComponentModel.ISupportInitialize)numFontSize).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDecimals).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDefaultYear).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTheme = null!;
    private ComboBox cbTheme = null!;
    private Label lblFontSize = null!;
    private NumericUpDown numFontSize = null!;
    private Label lblDecimals = null!;
    private NumericUpDown numDecimals = null!;
    private CheckBox chkThousands = null!;
    private CheckBox chkShowId = null!;
    private CheckBox chkConfirmDelete = null!;
    private CheckBox chkShowChart = null!;
    private CheckBox chkAutoLoad = null!;
    private Label lblDefaultYear = null!;
    private NumericUpDown numDefaultYear = null!;
    private Label lblDefaultQuarter = null!;
    private ComboBox cbDefaultQuarter = null!;
    private Label lblChartColor = null!;
    private Button btnChartColor = null!;
    private Panel panelColor = null!;
    private Button btnOk = null!;
    private Button btnCancel = null!;
    private Button btnDefault = null!;
}
