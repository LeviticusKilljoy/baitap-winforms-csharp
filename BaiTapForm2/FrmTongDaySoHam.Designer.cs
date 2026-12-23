namespace BaiTapForm2;

partial class FrmTongDaySoHam
{
    private System.ComponentModel.IContainer components = null!;

    private Label lblTitle = null!;
    private Label lblN = null!;
    private Label lblKetQua = null!;
    private TextBox txtN = null!;
    private TextBox txtKetQua = null!;
    private Button btnTinh = null!;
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
        btnTinh = new Button();
        btnLamLai = new Button();
        btnDong = new Button();

        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.DarkBlue;
        lblTitle.Location = new Point(85, 22);
        lblTitle.Text = "TỔNG DÃY SỐ (DÙNG HÀM)";

        lblN.AutoSize = true;
        lblN.Font = new Font("Segoe UI", 10F);
        lblN.Location = new Point(40, 72);
        lblN.Text = "Nhập số nguyên n:";

        txtN.Font = new Font("Segoe UI", 10F);
        txtN.Location = new Point(175, 69);
        txtN.Size = new Size(195, 25);
        txtN.TabIndex = 0;

        lblKetQua.AutoSize = true;
        lblKetQua.Font = new Font("Segoe UI", 10F);
        lblKetQua.Location = new Point(40, 112);
        lblKetQua.Text = "Tổng S(n):";

        txtKetQua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        txtKetQua.Location = new Point(175, 109);
        txtKetQua.ReadOnly = true;
        txtKetQua.Size = new Size(195, 25);
        txtKetQua.TabIndex = 1;

        btnTinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnTinh.Location = new Point(50, 162);
        btnTinh.Size = new Size(95, 34);
        btnTinh.TabIndex = 2;
        btnTinh.Text = "Tính tổng";
        btnTinh.UseVisualStyleBackColor = true;
        btnTinh.Click += btnTinh_Click;

        btnLamLai.Font = new Font("Segoe UI", 10F);
        btnLamLai.Location = new Point(160, 162);
        btnLamLai.Size = new Size(95, 34);
        btnLamLai.TabIndex = 3;
        btnLamLai.Text = "Làm lại";
        btnLamLai.UseVisualStyleBackColor = true;
        btnLamLai.Click += btnLamLai_Click;

        btnDong.Font = new Font("Segoe UI", 10F);
        btnDong.Location = new Point(270, 162);
        btnDong.Size = new Size(95, 34);
        btnDong.TabIndex = 4;
        btnDong.Text = "Đóng";
        btnDong.UseVisualStyleBackColor = true;
        btnDong.Click += (_, _) => Close();

        AcceptButton = btnTinh;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(415, 225);
        Controls.Add(btnDong);
        Controls.Add(btnLamLai);
        Controls.Add(btnTinh);
        Controls.Add(txtKetQua);
        Controls.Add(lblKetQua);
        Controls.Add(txtN);
        Controls.Add(lblN);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FrmTongDaySoHam";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 5 - Tổng dãy số (Hàm)";

        ResumeLayout(false);
        PerformLayout();
    }
}
