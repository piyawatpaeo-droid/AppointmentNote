using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AppointmentNote
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void AddBut_Click(object sender, EventArgs e)
        {
            
            var id = AppointmentID.Text?.Trim() ?? string.Empty;
            var subject = Subject.Text?.Trim() ?? string.Empty;
            var importance = Importance.SelectedItem?.ToString() ?? Importance.Text?.Trim() ?? string.Empty;
            var status = Status.SelectedItem?.ToString() ?? Status.Text?.Trim() ?? string.Empty;

            
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("กรุณากรอก AppointmentID", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppointmentID.Focus();
                
                return;
            }

            if (string.IsNullOrEmpty(subject))
            {
                MessageBox.Show("กรุณากรอก Subject", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Subject.Focus();
                
                return;
            }

            
            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Add("AppointmentID", "AppointmentID");
                dataGridView1.Columns.Add("Subject", "Subject");
                dataGridView1.Columns.Add("Importance", "Importance");
                dataGridView1.Columns.Add("Status", "Status");
            }

            
            if (dataGridView1.DataSource != null)
            {
                MessageBox.Show("ตารางถูกผูกกับแหล่งข้อมูล กรุณาเพิ่มข้อมูลลงในแหล่งข้อมูลแทนการเพิ่มแถวโดยตรง", "ข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            
            dataGridView1.Rows.Add(id, subject, importance, status);

            
            var summary = $"รหัสการนัด: {id}\nหัวข้อ: {subject}\nความสำคัญ: {importance}";
            MessageBox.Show(summary, "สรุปรายการ", MessageBoxButtons.OK, MessageBoxIcon.Information);

            
            AppointmentID.Clear();
            Subject.Clear();
            Importance.SelectedIndex = -1;
            Status.SelectedIndex = -1;
            AppointmentID.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
