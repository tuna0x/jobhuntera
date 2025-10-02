using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace qltv
{
    internal class mysql
    {
        private static MySqlConnection conn = new MySqlConnection("Server=52.175.37.189;Port=5001;Database=HospitalERP108;Uid=root;Pwd=123qwe!@#;");
        public void load_cbb(string sql, ComboBox cbb, string display, string value)
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DataRow dr = dt.NewRow();
            dr[display] = "---Lựa chọn---";
            dr[value] = "";
            dt.Rows.InsertAt(dr, 0);
            cbb.DataSource = dt;
            cbb.DisplayMember = display;
            cbb.ValueMember = value;
            conn.Close();
        }

        public void load_cbb_int(string sql, ComboBox cbb, string display, string value)
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DataRow dr = dt.NewRow();
            dr[display] = "---Lựa chọn---";
            dr[value] = DBNull.Value;
            dt.Rows.InsertAt(dr, 0);
            cbb.DataSource = dt;
            cbb.DisplayMember = display;
            cbb.ValueMember = value;
            conn.Close();
        }
        public void load_cbb_int_2word(string sql, ComboBox cbb, string display, String display2, string value)
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            // Tạo cột mới để ghép chuỗi id - name
            dt.Columns.Add("DisplayText", typeof(string), display + " + ' - ' + " + display2);

            // Thêm dòng mặc định đầu tiên
            DataRow dr = dt.NewRow();
            dr["DisplayText"] = "---Lựa chọn---";
            dr[value] = DBNull.Value;
            dt.Rows.InsertAt(dr, 0);

            cbb.DataSource = dt;
            cbb.DisplayMember = "DisplayText"; // Hiển thị: 1 - Tuna
            cbb.ValueMember = value;
            conn.Close();
        }
        public void show_data(string sql, DataGridView dgv)
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            da.SelectCommand = cmd;
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgv.DataSource = dt;
            cmd.Dispose();
            conn.Close();
        }
        public void insert(string sql)
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public void update(string sql)
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public int show_count(string sql)
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            int row = cmd.ExecuteNonQuery();
            conn.Close();
            return row;

        }

        public Boolean update_count(String sql)
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            int row = cmd.ExecuteNonQuery();
            conn.Close();
            return row > 0;
        }

        public void delete(string sql)
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public Boolean check(string sql)
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmd.Dispose();
            if (dt.Rows.Count > 0)
            {
                conn.Close();
                return true;
            }
            conn.Close();
            return false;

        }
    }
}
