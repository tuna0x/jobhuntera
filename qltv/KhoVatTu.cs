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
    public partial class KhoVatTu : Form
    {
        mysql db= new mysql();
        public KhoVatTu()
        {
            InitializeComponent();
            table.Columns[0].Width = 80;
            table.Columns[1].Width = 150;
            table.Columns[2].Width = 80;
            table.Columns[3].Width = 150;
            table.Columns[4].Width = 150;
            load();
            show();
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Form home=new TrangChu();
            home.Show();
            this.Hide();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void show()
        {
            String sql = "select TonKhoTaiSan.mataisan,TaiSan.tenTaiSan,soluongton,KhoTaiSan.tenKhoTS,HangSanXuat.tenHangSanXuat," +
                "NhaCungCap.tenNhaCungCap from TonKhoTaiSan\r\njoin TaiSan on TonKhoTaiSan.maTaiSan=TaiSan.maTaiSan\r\njoin KhoTaiSan" +
                " on  TonKhoTaiSan.maTonKhoTS=KhoTaiSan.maKhoTS\r\njoin HangSanXuat on TaiSan.maHangSanXuat=HangSanXuat.maHangSanXuat\r\n" +
                "join NhaCungCap on TaiSan.maNhaCungCap=NhaCungCap.maNhaCungCap";
            db.show_data(sql, table);
        }
        private void load()
        {
            nameTxt.DropDownWidth = 300;
            nameTxt.MaxDropDownItems = 5;
            nameTxt.IntegralHeight = false;
            locationTxt.DropDownWidth = 300;
            locationTxt.MaxDropDownItems = 5;
            locationTxt.IntegralHeight = false;
            findNameTxt.DropDownWidth = 300;
            findNameTxt.MaxDropDownItems = 5;
            findNameTxt.IntegralHeight = false;
            String sql1 = "select * from TaiSan";
            db.load_cbb(sql1, nameTxt, "tenTaiSan", "maTaiSan");
            String sql2 = "select * from KhoTaiSan";
            db.load_cbb(sql2, locationTxt, "tenKhoTS", "maKhoTS");
            db.load_cbb(sql1, findNameTxt, "tenTaiSan", "maTaiSan");
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            String name=nameTxt.SelectedValue.ToString();
            String location= locationTxt.SelectedValue.ToString();
            int soluong=int.Parse(quantityTxt.Text);
            String sql = "insert into TonKhoTaiSan(mataisan,maTonKhoTS,soLuongton) values(N'"+name+"',N'"+location+"',"+soluong+")";
            db.insert(sql);
            show();
            MessageBox.Show("Thêm kho vật tư thành công");

        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            String name = nameTxt.SelectedValue.ToString();
            String location = locationTxt.SelectedValue.ToString();
            int soluong = int.Parse(quantityTxt.Text);
            String sql = "update TonKhoTaiSan set soLuongton="+soluong+" where maTaiSan=N'"+name+"' and maTonKhoTS=N'"+location+"'";
                db.update(sql);
            show();
            MessageBox.Show("Cập nhật kho vật tư thành công");
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            String name = nameTxt.SelectedValue.ToString();
            String location = locationTxt.SelectedValue.ToString();
            String sql = "delete from TonKhoTaiSan where maTaiSan=N'"+name+"' and maTonKhoTS=N'"+location+"'";
            db.delete(sql);
            show();
            MessageBox.Show("Xóa kho vật tư thành công");
        }

        private void findBtn_Click(object sender, EventArgs e)
        {
            String name = findNameTxt.SelectedValue.ToString();
            if (name == "")
            {
                show();
            }
            else
            {
                String sql = "select TonKhoTaiSan.mataisan,TaiSan.tenTaiSan,soluongton,KhoTaiSan.tenKhoTS,HangSanXuat.tenHangSanXuat," +
                "NhaCungCap.tenNhaCungCap from TonKhoTaiSan\r\njoin TaiSan on TonKhoTaiSan.maTaiSan=TaiSan.maTaiSan\r\njoin khotaisan" +
                " on  TonKhoTaiSan.maTonKhoTS=KhoTaiSan.maKhoTS\r\njoin HangSanXuat on TaiSan.maHangSanXuat=HangSanXuat.maHangSanXuat\r\n" +
                "join NhaCungCap on TaiSan.maNhaCungCap=NhaCungCap.maNhaCungCap where TonKhoTaiSan.maTaiSan=N'" + name + "'";
                db.show_data(sql, table);
            }
        }
    }
}
