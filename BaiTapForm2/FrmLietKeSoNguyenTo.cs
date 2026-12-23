namespace BaiTapForm2;

public partial class FrmLietKeSoNguyenTo : Form
{
    public FrmLietKeSoNguyenTo()
    {
        InitializeComponent();
    }

    private void btnLietKe_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtN.Text.Trim(), out int n))
        {
            MessageBox.Show("Vui lòng nhập số nguyên n hợp lệ!", "Lỗi nhập liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtN.Focus();
            txtN.SelectAll();
            return;
        }

        if (n < 2)
        {
            txtKetQua.Text = "Không có số nguyên tố nào <= " + n;
            return;
        }

        var primes = new List<int>();
        for (int i = 2; i <= n; i++)
        {
            if (LaSoNguyenTo(i))
            {
                primes.Add(i);
            }
        }

        txtKetQua.Text = string.Join(", ", primes);
    }

    private static bool LaSoNguyenTo(int x)
    {
        if (x < 2) return false;
        for (int i = 2; i * i <= x; i++)
        {
            if (x % i == 0) return false;
        }
        return true;
    }

    private void btnLamLai_Click(object? sender, EventArgs e)
    {
        txtN.Clear();
        txtKetQua.Clear();
        txtN.Focus();
    }
}
