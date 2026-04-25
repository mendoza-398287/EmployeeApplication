using System;
using System.Windows.Forms;
using EmployeeNamespace;      

namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {
        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeId.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtPosition.Text))
            {
                MessageBox.Show("All fields marked with * are required.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            Employee emp = new Employee(
                txtEmployeeId.Text.Trim(),
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                txtPosition.Text.Trim()
            );

            dgvEmployees.Rows.Add(
                emp.EmployeeId,
                emp.FirstName,
                emp.LastName,
                emp.Position
            );

            txtEmployeeId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPosition.Clear();
            txtEmployeeId.Focus();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}