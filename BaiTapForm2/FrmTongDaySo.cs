namespace BaiTapForm2;

public partial class FrmTongDaySo : Form
{
    public FrmTongDaySo()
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

        long tong = 0;
        for (int i = 1; i <= n; i++)
        {
            tong += i;
        }

        txtKetQua.Text = tong.ToString();
    }

    private void btnLamLai_Click(object? sender, EventArgs e)
    {
        txtN.Clear();
        txtKetQua.Clear();
        txtN.Focus();
    }
}
