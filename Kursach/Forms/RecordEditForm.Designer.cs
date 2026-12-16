#nullable enable

namespace Kursach.Forms;

partial class RecordEditForm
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
        lblLocation = new Label();
        cbLocation = new ComboBox();
        lblType = new Label();
        cbType = new ComboBox();
        lblIndicator = new Label();
        cbIndicator = new ComboBox();
        lblYear = new Label();
        numYear = new NumericUpDown();
        lblQuarter = new Label();
        cbQuarter = new ComboBox();
        lblPrice = new Label();
        numPrice = new NumericUpDown();
        btnOk = new Button();
        btnCancel = new Button();
        lblNote = new Label();
        ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
        SuspendLayout();
        //
        // lblLocation
        //
        lblLocation.AutoSize = true;
        lblLocation.Location = new Point(18, 22);
        lblLocation.Name = "lblLocation";
        lblLocation.Size = new Size(60, 15);
        lblLocation.TabIndex = 0;
        lblLocation.Text = "Локация:";
        //
        // cbLocation
        //
        cbLocation.FormattingEnabled = true;
        cbLocation.Location = new Point(190, 18);
        cbLocation.Name = "cbLocation";
        cbLocation.Size = new Size(250, 23);
        cbLocation.TabIndex = 1;
        //
        // lblType
        //
        lblType.AutoSize = true;
        lblType.Location = new Point(18, 58);
        lblType.Name = "lblType";
        lblType.Size = new Size(31, 15);
        lblType.TabIndex = 2;
        lblType.Text = "Тип:";
        //
        // cbType
        //
        cbType.FormattingEnabled = true;
        cbType.Location = new Point(190, 54);
        cbType.Name = "cbType";
        cbType.Size = new Size(250, 23);
        cbType.TabIndex = 3;
        //
        // lblIndicator
        //
        lblIndicator.AutoSize = true;
        lblIndicator.Location = new Point(18, 94);
        lblIndicator.Name = "lblIndicator";
        lblIndicator.Size = new Size(77, 15);
        lblIndicator.TabIndex = 4;
        lblIndicator.Text = "Категория:";
        //
        // cbIndicator
        //
        cbIndicator.DropDownStyle = ComboBoxStyle.DropDownList;
        cbIndicator.FormattingEnabled = true;
        cbIndicator.Location = new Point(190, 90);
        cbIndicator.Name = "cbIndicator";
        cbIndicator.Size = new Size(250, 23);
        cbIndicator.TabIndex = 5;
        //
        // lblYear
        //
        lblYear.AutoSize = true;
        lblYear.Location = new Point(18, 130);
        lblYear.Name = "lblYear";
        lblYear.Size = new Size(29, 15);
        lblYear.TabIndex = 6;
        lblYear.Text = "Год:";
        //
        // numYear
        //
        numYear.Location = new Point(190, 126);
        numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
        numYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
        numYear.Name = "numYear";
        numYear.Size = new Size(110, 23);
        numYear.TabIndex = 7;
        numYear.Value = new decimal(new int[] { 2025, 0, 0, 0 });
        //
        // lblQuarter
        //
        lblQuarter.AutoSize = true;
        lblQuarter.Location = new Point(18, 166);
        lblQuarter.Name = "lblQuarter";
        lblQuarter.Size = new Size(55, 15);
        lblQuarter.TabIndex = 8;
        lblQuarter.Text = "Квартал:";
        //
        // cbQuarter
        //
        cbQuarter.DropDownStyle = ComboBoxStyle.DropDownList;
        cbQuarter.FormattingEnabled = true;
        cbQuarter.Location = new Point(190, 162);
        cbQuarter.Name = "cbQuarter";
        cbQuarter.Size = new Size(110, 23);
        cbQuarter.TabIndex = 9;
        //
        // lblPrice
        //
        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(18, 202);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(110, 15);
        lblPrice.TabIndex = 10;
        lblPrice.Text = "Цена, руб. за ед.:";
        //
        // numPrice
        //
        numPrice.DecimalPlaces = 2;
        numPrice.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        numPrice.Location = new Point(190, 198);
        numPrice.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        numPrice.Name = "numPrice";
        numPrice.Size = new Size(250, 23);
        numPrice.TabIndex = 11;
        numPrice.ThousandsSeparator = true;
        //
        // btnOk
        //
        btnOk.Location = new Point(250, 250);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(92, 30);
        btnOk.TabIndex = 13;
        btnOk.Text = "Сохранить";
        btnOk.UseVisualStyleBackColor = false;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(348, 250);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(92, 30);
        btnCancel.TabIndex = 14;
        btnCancel.Text = "Отмена";
        btnCancel.UseVisualStyleBackColor = false;
        //
        // lblNote
        //
        lblNote.AutoSize = true;
        lblNote.Location = new Point(18, 232);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(130, 15);
        lblNote.TabIndex = 12;
        lblNote.Text = "Поля обязательны для заполнения";
        //
        // RecordEditForm
        //
        AcceptButton = btnOk;
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(460, 296);
        Controls.Add(lblNote);
        Controls.Add(btnCancel);
        Controls.Add(btnOk);
        Controls.Add(numPrice);
        Controls.Add(lblPrice);
        Controls.Add(cbQuarter);
        Controls.Add(lblQuarter);
        Controls.Add(numYear);
        Controls.Add(lblYear);
        Controls.Add(cbIndicator);
        Controls.Add(lblIndicator);
        Controls.Add(cbType);
        Controls.Add(lblType);
        Controls.Add(cbLocation);
        Controls.Add(lblLocation);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RecordEditForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Запись";
        ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
        ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblLocation = null!;
    private ComboBox cbLocation = null!;
    private Label lblType = null!;
    private ComboBox cbType = null!;
    private Label lblIndicator = null!;
    private ComboBox cbIndicator = null!;
    private Label lblYear = null!;
    private NumericUpDown numYear = null!;
    private Label lblQuarter = null!;
    private ComboBox cbQuarter = null!;
    private Label lblPrice = null!;
    private NumericUpDown numPrice = null!;
    private Button btnOk = null!;
    private Button btnCancel = null!;
    private Label lblNote = null!;
}
