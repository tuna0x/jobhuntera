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
    public partial class TaiSan : Form
    {
        mysql db = new mysql();
        public TaiSan()
        {
            InitializeComponent();
            load();
            show();
            load();
        }

        private void show()
        {
            String sql = "select mataisan,tentaisan,LoaiTaiSan.tenLoaiTaiSan,HangSanXuat.tenHangSanXuat," +
                "NhaCungCap.tenNhaCungCap,xuatxu,ngaymua,vitridat,TaiSan.ghichu from TaiSan\r\njoin LoaiTaiSan on TaiSan.maLoaiTaiSan" +
                "=LoaiTaiSan.maLoaiTaiSan\r\njoin NhaCungCap on TaiSan.maNhaCungCap=NhaCungCap.maNhaCungCap\r\njoin HangSanXuat on" +
                " TaiSan.maHangSanXuat=HangSanXuat.maHangSanXuat";
            db.show_data(sql, table);
        }
        private void load()
        {
            assetTypeTxt.DropDownWidth = 300;
            assetTypeTxt.MaxDropDownItems = 5;
            assetTypeTxt.IntegralHeight = false;
            manufacturerTxt.DropDownWidth = 300;
            manufacturerTxt.MaxDropDownItems = 5;
            manufacturerTxt.IntegralHeight = false;
            supplierTxt.DropDownWidth = 350;
            supplierTxt.MaxDropDownItems = 5;
            supplierTxt.IntegralHeight = false;
            String sql1 = "select * from LoaiTaiSan";
            db.load_cbb(sql1, assetTypeTxt, "tenLoaiTaiSan", "maLoaiTaiSan");
            String sql2 = "select * from HangSanXuat";
            db.load_cbb(sql2, manufacturerTxt, "tenHangSanXuat", "maHangSanXuat");
            String sql3 = "select * from NhaCungCap";
            db.load_cbb(sql3, supplierTxt, "tenNhaCungCap", "maNhaCungCap");
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            String id= idTxt.Text;
            String name = nameTxt.Text;
            String assetType = assetTypeTxt.SelectedValue.ToString();
            String manufacturer = manufacturerTxt.SelectedValue.ToString();
            String supplier = supplierTxt.SelectedValue.ToString();
            String origin = originTxt.Text;
            String date = dateTxt.Value.ToString("yyyy-MM-dd");
            String location = locationTxt.Text;
            String note = noteTxt.Text;
            String nguoitao = "QuanLy";
            String sql = "insert into TaiSan(mataisan,tentaisan,maloaitaisan,mahangsanxuat,manhacungcap,xuatxu,ngaymua,vitridat,ghichu,nguoitao)" +
                " values('" + id + "',N'" + name + "','" + assetType + "','" + manufacturer + "','" + supplier + "'" +
                ",N'" + origin + "','" + date + "',N'" + location + "',N'" + note + "','" + nguoitao + "')";
            db.insert(sql);
            show();
            MessageBox.Show("Thêm tài sản thành công");
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Form home=new TrangChu();
            home.Show();
            this.Hide();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            String id = idTxt.Text;
            String name = nameTxt.Text;
            String assetType = assetTypeTxt.SelectedValue.ToString();
            String manufacturer = manufacturerTxt.SelectedValue.ToString();
            String supplier = supplierTxt.SelectedValue.ToString();
            String origin = originTxt.Text;
            String date = dateTxt.Value.ToString("yyyy-MM-dd");
            String location = locationTxt.Text;
            String note = noteTxt.Text;
            String sql = "update TaiSan set tentaisan=N'" + name + "',maloaitaisan='" + assetType + "',mahangsanxuat='" + manufacturer + "',manhacungcap='" + supplier + "'" +
                ",xuatxu=N'" + origin + "',ngaymua='" + date + "',vitridat=N'" + location + "',ghichu=N'" + note + "' where mataisan='" + id + "'";
            db.update(sql);
            show();
            MessageBox.Show("Cập nhật tài sản thành công");
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            String id = idTxt.Text;
            String sql = "delete from TaiSan where mataisan='" + id + "'";
            db.delete(sql);
            show();
            MessageBox.Show("Xóa tài sản thành công");
        }

        private void findBtn_Click(object sender, EventArgs e)
        {
            String name = findNameTxt.Text;
            String origin = findOriginTxt.Text;
            if (name == "" && origin == "")
            {
                show();
            }
            else
            {
                String sql = "select mataisan,tentaisan,LoaiTaiSan.tenLoaiTaiSan,HangSanXuat.tenHangSanXuat," +
                "NhaCungCap.tenNhaCungCap,xuatxu,ngaymua,vitridat,TaiSan.ghichu from taisan\r\njoin LoaiTaiSan on TaiSan.maLoaiTaiSan" +
                "=LoaiTaiSan.maLoaiTaiSan\r\njoin NhaCungCap on TaiSan.maNhaCungCap=NhaCungCap.maNhaCungCap\r\njoin HangSanXuat on" +
                " TaiSan.maHangSanXuat=HangSanXuat.maHangSanXuat where tentaisan like N'%" + name + "%' and xuatxu like N'%" + origin + "%'";
                db.show_data(sql, table);

            }
        }
    }
}
