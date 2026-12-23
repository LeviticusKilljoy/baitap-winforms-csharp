namespace BaiTapForm2;

partial class FrmLietKeSoNguyenTo
{
    private System.ComponentModel.IContainer components = null!;

    private Label lblTitle = null!;
    private Label lblN = null!;
    private Label lblKetQua = null!;
    private TextBox txtN = null!;
    private TextBox txtKetQua = null!;
    private Button btnLietKe = null!;
    private Button btnLamLai = null!;
    private Button btnDong = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblN = new Label();
        lblKetQua = new Label();
        txtN = new TextBox();
        txtKetQua = new TextBox();
        btnLietKe = new Button();
        btnLamLai = new Button();
        btnDong = new Button();

        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.DarkBlue;
        lblTitle.Location = new Point(75, 22);
        lblTitle.Text = "LIỆT KÊ SỐ NGUYÊN TỐ <= n";

        lblN.AutoSize = true;
        lblN.Font = new Font("Segoe UI", 10F);
        lblN.Location = new Point(40, 72);
        lblN.Text = "Nhập số nguyên n:";

        txtN.Font = new Font("Segoe UI", 10F);
        txtN.Location = new Point(175, 69);
        txtN.Size = new Size(205, 25);
        txtN.TabIndex = 0;

        lblKetQua.AutoSize = true;
        lblKetQua.Font = new Font("Segoe UI", 10F);
        lblKetQua.Location = new Point(40, 112);
        lblKetQua.Text = "Các số nguyên tố:";

        txtKetQua.Font = new Font("Segoe UI", 10F);
        txtKetQua.Location = new Point(175, 109);
        txtKetQua.Multiline = true;
        txtKetQua.ReadOnly = true;
        txtKetQua.ScrollBars = ScrollBars.Vertical;
        txtKetQua.Size = new Size(205, 75);
        txtKetQua.TabIndex = 1;

        btnLietKe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLietKe.Location = new Point(55, 205);
        btnLietKe.Size = new Size(95, 34);
        btnLietKe.TabIndex = 2;
        btnLietKe.Text = "Liệt kê";
        btnLietKe.UseVisualStyleBackColor = true;
        btnLietKe.Click += btnLietKe_Click;

        btnLamLai.Font = new Font("Segoe UI", 10F);
        btnLamLai.Location = new Point(165, 205);
        btnLamLai.Size = new Size(95, 34);
        btnLamLai.TabIndex = 3;
        btnLamLai.Text = "Làm lại";
        btnLamLai.UseVisualStyleBackColor = true;
        btnLamLai.Click += btnLamLai_Click;

        btnDong.Font = new Font("Segoe UI", 10F);
        btnDong.Location = new Point(275, 205);
        btnDong.Size = new Size(95, 34);
        btnDong.TabIndex = 4;
        btnDong.Text = "Đóng";
        btnDong.UseVisualStyleBackColor = true;
        btnDong.Click += (_, _) => Close();

        AcceptButton = btnLietKe;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(425, 265);
        Controls.Add(btnDong);
        Controls.Add(btnLamLai);
        Controls.Add(btnLietKe);
        Controls.Add(txtKetQua);
        Controls.Add(lblKetQua);
        Controls.Add(txtN);
        Controls.Add(lblN);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FrmLietKeSoNguyenTo";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 4 - Liệt kê số nguyên tố";

        ResumeLayout(false);
        PerformLayout();
    }
}
