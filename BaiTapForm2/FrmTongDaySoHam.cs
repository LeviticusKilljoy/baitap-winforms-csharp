namespace BaiTapForm2;

public partial class FrmTongDaySoHam : Form
{
    public FrmTongDaySoHam()
    {
        InitializeComponent();
    }

    private void btnTinh_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtN.Text.Trim(), out int n) || n < 1)
        {
            MessageBox.Show("Vui lòng nhập số nguyên dương n (>= 1)!", "Lỗi nhập liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtN.Focus();
            txtN.SelectAll();
            return;
        }

        long ketQua = TinhTongDaySo(n);
        txtKetQua.Text = ketQua.ToString();
    }

    /// <summary>
    /// Hàm tính tổng dãy số 1 + 2 + ... + n.
    /// </summary>
    private static long TinhTongDaySo(int n)
    {
        long tong = 0;
        for (int i = 1; i <= n; i++)
        {
            tong += i;
        }
        return tong;
    }

    private void btnLamLai_Click(object? sender, EventArgs e)
    {
        txtN.Clear();
        txtKetQua.Clear();
        txtN.Focus();
    }
}
