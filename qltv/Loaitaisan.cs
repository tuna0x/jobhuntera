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
   
    public partial class Loaitaisan : Form
    {
        mysql db = new mysql();
        public Loaitaisan()
        {
            InitializeComponent();
            table.Columns[0].Width = 80;
            table.Columns[1].Width = 200;
            table.Columns[2].Width = 300;
            show();

        }


        private void show ()
        {
            String sql = "select maLoaiTaiSan, tenLoaiTaiSan, moTa,thoigiankhauhao,tylekhauhao,trangthai from LoaiTaiSan";
            db.show_data(sql, this.table);
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form home = new TrangChu();
            home.Show();
            this.Hide();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            String id = idTxt.Text;
            String name = nameTxt.Text;
            String des = descriptionTxt.Text;
            if (id.Equals("") || name.Equals(""))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
            }
            else
            {
                String sql = "insert into LoaiTaiSan(maloaitaisan,tenloaitaisan,mota) values('" + id + "', N'" + name + "', N'" + des + "')";
                db.insert(sql);
                show();
                MessageBox.Show("Thêm thành công!");
            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            String id = idTxt.Text;
            String name = nameTxt.Text;
            String des = descriptionTxt.Text;
                String sql = "update LoaiTaiSan set tenloaitaisan = N'" + name + "', mota = N'" + des + "' where maloaitaisan = '" + id + "'";
                db.update(sql);
                show();
            MessageBox.Show("Cập nhật thành công!");

        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            String id = idTxt.Text;
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", buttons);
            if (result == DialogResult.Yes)
            {
                String sql = "delete from LoaiTaiSan where maloaitaisan = '" + id + "'";
                db.delete(sql);
                show();
                MessageBox.Show("Xóa thành công!");
            }
        }

        private void findBtn_Click(object sender, EventArgs e)
        {
            String findName = findNameTxt.Text;
            if (findName.Equals(""))
            {
                show();
            }
            else
            {
                String sql = "select maLoaiTaiSan, tenLoaiTaiSan, moTa,thoigiankhauhao,tylekhauhao,trangthai from LoaiTaiSan where tenloaitaisan like N'%" + findName + "%'";
                db.show_data(sql, this.table);
            }
        }
    }
}
