namespace BaiTapForm2;

public partial class FrmPhuongTrinhBac1 : Form
{
    public FrmPhuongTrinhBac1()
    {
        InitializeComponent();
    }

    private void btnGiai_Click(object? sender, EventArgs e)
    {
        if (!double.TryParse(txtA.Text.Trim(), out double a))
        {
            MessageBox.Show("Vui lòng nhập hệ số a là một số hợp lệ!", "Lỗi nhập liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtA.Focus();
            txtA.SelectAll();
            return;
        }

        if (!double.TryParse(txtB.Text.Trim(), out double b))
        {
            MessageBox.Show("Vui lòng nhập hệ số b là một số hợp lệ!", "Lỗi nhập liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtB.Focus();
            txtB.SelectAll();
            return;
        }

        txtKetQua.Text = GiaiPhuongTrinhBac1(a, b);
    }

    /// <summary>
    /// Giải phương trình bậc 1 dạng ax + b = 0.
    /// </summary>
    public static string GiaiPhuongTrinhBac1(double a, double b)
    {
        if (a == 0)
        {
            return b == 0
                ? "Phương trình vô số nghiệm"
                : "Phương trình vô nghiệm";
        }

        double x = -b / a;
        if (x == 0) x = 0; // Tránh hiển thị -0
        return $"x = {x:0.####}";
    }

    private void btnLamLai_Click(object? sender, EventArgs e)
    {
        txtA.Clear();
        txtB.Clear();
        txtKetQua.Clear();
        txtA.Focus();
    }

    private void btnThoat_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
