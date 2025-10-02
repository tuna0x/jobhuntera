using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace qltv
{
    public partial class TrangChu : Form
    {
        public TrangChu()
        {
            InitializeComponent();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void loaiTaiSanBtn_Click(object sender, EventArgs e)
        {
            Form loaitaisan = new Loaitaisan();
            loaitaisan.Show();
            this.Hide();
        }

        private void taiSanBtn_Click(object sender, EventArgs e)
        {
            Form taisan = new TaiSan();
            taisan.Show();
            this.Hide();

        }

        private void khoVatTuBtn_Click(object sender, EventArgs e)
        {
            Form khoVat = new KhoVatTu();
            khoVat.Show();
            this.Hide();
        }
    }
}
