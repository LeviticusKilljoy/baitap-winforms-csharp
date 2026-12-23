namespace BaiTapForm2;

public partial class FrmTimSoDao : Form
{
    public FrmTimSoDao()
    {
        InitializeComponent();
    }

    private void btnTim_Click(object? sender, EventArgs e)
    {
        if (!long.TryParse(txtN.Text.Trim(), out long n))
        {
            MessageBox.Show("Vui lòng nhập một số nguyên hợp lệ!", "Lỗi nhập liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtN.Focus();
            txtN.SelectAll();
            return;
        }

        long sign = n < 0 ? -1 : 1;
        long temp = Math.Abs(n);
        long soDao = 0;

        while (temp > 0)
        {
            soDao = soDao * 10 + (temp % 10);
            temp /= 10;
        }

        txtKetQua.Text = (soDao * sign).ToString();
    }

    private void btnLamLai_Click(object? sender, EventArgs e)
    {
        txtN.Clear();
        txtKetQua.Clear();
        txtN.Focus();
    }
}
