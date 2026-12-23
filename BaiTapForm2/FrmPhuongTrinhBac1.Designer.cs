namespace BaiTapForm2;

partial class FrmPhuongTrinhBac1
{
    private System.ComponentModel.IContainer components = null!;

    private MenuStrip menuStrip1 = null!;
    private ToolStripMenuItem mnuChuyenBai = null!;
    private ToolStripMenuItem mnuBai2 = null!;
    private ToolStripMenuItem mnuBai3 = null!;
    private ToolStripMenuItem mnuBai4 = null!;
    private ToolStripMenuItem mnuBai5 = null!;

    private Label lblTitle = null!;
    private Label lblA = null!;
    private Label lblB = null!;
    private Label lblKetQua = null!;
    private TextBox txtA = null!;
    private TextBox txtB = null!;
    private TextBox txtKetQua = null!;
    private Button btnGiai = null!;
    private Button btnLamLai = null!;
    private Button btnThoat = null!;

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
        menuStrip1 = new MenuStrip();
        mnuChuyenBai = new ToolStripMenuItem();
        mnuBai2 = new ToolStripMenuItem();
        mnuBai3 = new ToolStripMenuItem();
        mnuBai4 = new ToolStripMenuItem();
        mnuBai5 = new ToolStripMenuItem();
        lblTitle = new Label();
        lblA = new Label();
        lblB = new Label();
        lblKetQua = new Label();
        txtA = new TextBox();
        txtB = new TextBox();
        txtKetQua = new TextBox();
        btnGiai = new Button();
        btnLamLai = new Button();
        btnThoat = new Button();

        menuStrip1.SuspendLayout();
        SuspendLayout();

        // menuStrip1
        menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChuyenBai });
        menuStrip1.Location = new Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Size = new Size(440, 24);
        menuStrip1.TabIndex = 0;

        // mnuChuyenBai
        mnuChuyenBai.DropDownItems.AddRange(new ToolStripItem[] { mnuBai2, mnuBai3, mnuBai4, mnuBai5 });
        mnuChuyenBai.Name = "mnuChuyenBai";
        mnuChuyenBai.Size = new Size(85, 20);
        mnuChuyenBai.Text = "Chuyển bài";

        mnuBai2.Name = "mnuBai2";
        mnuBai2.Text = "Bài 2: Tổng dãy số";
        mnuBai2.Click += (_, _) => new FrmTongDaySo().Show();

        mnuBai3.Name = "mnuBai3";
        mnuBai3.Text = "Bài 3: Tìm số đảo";
        mnuBai3.Click += (_, _) => new FrmTimSoDao().Show();

        mnuBai4.Name = "mnuBai4";
        mnuBai4.Text = "Bài 4: Liệt kê số nguyên tố";
        mnuBai4.Click += (_, _) => new FrmLietKeSoNguyenTo().Show();

        mnuBai5.Name = "mnuBai5";
        mnuBai5.Text = "Bài 5: Tổng dãy số (Hàm)";
        mnuBai5.Click += (_, _) => new FrmTongDaySoHam().Show();

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.DarkBlue;
        lblTitle.Location = new Point(55, 42);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(330, 25);
        lblTitle.Text = "GIẢI PHƯƠNG TRÌNH BẬC 1 (ax + b = 0)";

        // lblA
        lblA.AutoSize = true;
        lblA.Font = new Font("Segoe UI", 10F);
        lblA.Location = new Point(45, 92);
        lblA.Name = "lblA";
        lblA.Text = "Nhập hệ số a:";

        // txtA
        txtA.Font = new Font("Segoe UI", 10F);
        txtA.Location = new Point(165, 89);
        txtA.Name = "txtA";
        txtA.Size = new Size(220, 25);
        txtA.TabIndex = 1;

        // lblB
        lblB.AutoSize = true;
        lblB.Font = new Font("Segoe UI", 10F);
        lblB.Location = new Point(45, 132);
        lblB.Name = "lblB";
        lblB.Text = "Nhập hệ số b:";

        // txtB
        txtB.Font = new Font("Segoe UI", 10F);
        txtB.Location = new Point(165, 129);
        txtB.Name = "txtB";
        txtB.Size = new Size(220, 25);
        txtB.TabIndex = 2;

        // lblKetQua
        lblKetQua.AutoSize = true;
        lblKetQua.Font = new Font("Segoe UI", 10F);
        lblKetQua.Location = new Point(45, 172);
        lblKetQua.Name = "lblKetQua";
        lblKetQua.Text = "Kết quả:";

        // txtKetQua
        txtKetQua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        txtKetQua.Location = new Point(165, 169);
        txtKetQua.Name = "txtKetQua";
        txtKetQua.ReadOnly = true;
        txtKetQua.Size = new Size(220, 25);
        txtKetQua.TabIndex = 3;

        // btnGiai
        btnGiai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGiai.Location = new Point(65, 222);
        btnGiai.Name = "btnGiai";
        btnGiai.Size = new Size(95, 34);
        btnGiai.TabIndex = 4;
        btnGiai.Text = "Giải";
        btnGiai.UseVisualStyleBackColor = true;
        btnGiai.Click += btnGiai_Click;

        // btnLamLai
        btnLamLai.Font = new Font("Segoe UI", 10F);
        btnLamLai.Location = new Point(175, 222);
        btnLamLai.Name = "btnLamLai";
        btnLamLai.Size = new Size(95, 34);
        btnLamLai.TabIndex = 5;
        btnLamLai.Text = "Làm lại";
        btnLamLai.UseVisualStyleBackColor = true;
        btnLamLai.Click += btnLamLai_Click;

        // btnThoat
        btnThoat.Font = new Font("Segoe UI", 10F);
        btnThoat.Location = new Point(285, 222);
        btnThoat.Name = "btnThoat";
        btnThoat.Size = new Size(95, 34);
        btnThoat.TabIndex = 6;
        btnThoat.Text = "Thoát";
        btnThoat.UseVisualStyleBackColor = true;
        btnThoat.Click += btnThoat_Click;

        // FrmPhuongTrinhBac1
        AcceptButton = btnGiai;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(440, 285);
        Controls.Add(btnThoat);
        Controls.Add(btnLamLai);
        Controls.Add(btnGiai);
        Controls.Add(txtKetQua);
        Controls.Add(lblKetQua);
        Controls.Add(txtB);
        Controls.Add(lblB);
        Controls.Add(txtA);
        Controls.Add(lblA);
        Controls.Add(lblTitle);
        Controls.Add(menuStrip1);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MainMenuStrip = menuStrip1;
        MaximizeBox = false;
        Name = "FrmPhuongTrinhBac1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bài 1 - Giải phương trình bậc 1";

        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
