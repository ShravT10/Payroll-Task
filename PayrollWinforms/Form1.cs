using System;
using System.Windows.Forms;

namespace PayrollWinForms
{
    public partial class Form1 : Form
    {
        private EmployeeRepository _repo;

        public Form1()
        {
            InitializeComponent();

            try
            {
                _repo = new EmployeeRepository();

                if (_repo.TestConnection(out string msg))
                {
                    MessageBox.Show("DB connection successful: " + msg, "DB Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("DB connection failed: " + msg, "DB Test", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing repository: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private void LoadAllEmployees(string orderBySalary = "ASC")
        {
            try
            {
                var dt = _repo.GetAll(orderBySalary);
                dgvEmployees.DataSource = dt;

                if (dgvEmployees.Rows.Count > 0)
                    dgvEmployees.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employees: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadAllEmployees("ASC");
        }
        
        private void btnViewDesc_Click(object sender, EventArgs e)
        {
            LoadAllEmployees("DESC");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
           
            if (!int.TryParse(txtEmployeeID.Text.Trim(), out int id))
            {
                MessageBox.Show("Enter a valid integer for Employee ID before updating.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmployeeID.Focus();
                return;
            }

          
            var first = txtFirstName.Text.Trim();
            var last = txtLastName.Text.Trim();
            var dept = txtDepartment.Text.Trim();
            if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last) || string.IsNullOrWhiteSpace(dept))
            {
                MessageBox.Show("First name, Last name and Department cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtSalary.Text.Trim(), out decimal salary))
            {
                MessageBox.Show("Enter a valid number for Salary.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalary.Focus();
                return;
            }

            try
            {
                if (!_repo.Exists(id))
                {
                    MessageBox.Show($"Employee with ID {id} does not exist.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var emp = new Employee
                {
                    Employee_ID = id,
                    First_Name = first,
                    Last_Name = last,
                    Department = dept,
                    Salary = salary
                };

                var ok = _repo.Update(emp);
                if (ok)
                {
                    MessageBox.Show("Employee updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllEmployees(); 
                }
                else
                {
                    MessageBox.Show("No rows were updated. Please check the ID.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating employee: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = _repo.GetDepartmentStats();
                dgvEmployees.DataSource = dt;
             
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading department stats: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.DataSource == null || dgvEmployees.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.Title = "Save CSV File";
                sfd.FileName = "Employees.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName))
                        {
                           
                            for (int i = 0; i < dgvEmployees.Columns.Count; i++)
                            {
                                sw.Write(dgvEmployees.Columns[i].HeaderText);
                                if (i < dgvEmployees.Columns.Count - 1) sw.Write(",");
                            }
                            sw.WriteLine();

                           
                            foreach (DataGridViewRow row in dgvEmployees.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    for (int i = 0; i < dgvEmployees.Columns.Count; i++)
                                    {
                                        var value = row.Cells[i].Value?.ToString().Replace(",", ""); // remove commas
                                        sw.Write(value);
                                        if (i < dgvEmployees.Columns.Count - 1) sw.Write(",");
                                    }
                                    sw.WriteLine();
                                }
                            }
                        }

                        MessageBox.Show("CSV exported successfully:\n" + sfd.FileName,
                                        "Export CSV",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error exporting CSV: " + ex.Message,
                                        "Export CSV",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
           
            if (!int.TryParse(txtEmployeeID.Text.Trim(), out int id))
            {
                MessageBox.Show("Enter a valid integer for Employee ID to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmployeeID.Focus();
                return;
            }

            var confirm = MessageBox.Show($"Are you sure you want to DELETE employee with ID {id}? This action cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                if (!_repo.Exists(id))
                {
                    MessageBox.Show($"Employee with ID {id} does not exist.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var ok = _repo.Delete(id);
                if (ok)
                {
                    MessageBox.Show("Employee deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    
                    txtEmployeeID.Text = "";
                    txtFirstName.Text = "";
                    txtLastName.Text = "";
                    txtDepartment.Text = "";
                    txtSalary.Text = "";

                    LoadAllEmployees();
                }
                else
                {
                    MessageBox.Show("Delete failed. Please check the ID.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting employee: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void btnSearch_Click(object sender, EventArgs e)
        {
            
            if (!int.TryParse(txtEmployeeID.Text.Trim(), out int id))
            {
                MessageBox.Show("Enter a valid integer Employee ID to search.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmployeeID.Focus();
                return;
            }

            try
            {
                var emp = _repo.GetById(id);
                if (emp == null)
                {
                    MessageBox.Show($"No employee found with ID {id}.", "Not found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    txtFirstName.Text = "";
                    txtLastName.Text = "";
                    txtDepartment.Text = "";
                    txtSalary.Text = "";
                    
                    if (dgvEmployees.DataSource != null)
                        dgvEmployees.ClearSelection();
                    return;
                }

                
                txtFirstName.Text = emp.First_Name;
                txtLastName.Text = emp.Last_Name;
                txtDepartment.Text = emp.Department;
                txtSalary.Text = emp.Salary.ToString("0.##");

                
                if (dgvEmployees.DataSource != null)
                {
                    foreach (DataGridViewRow row in dgvEmployees.Rows)
                    {
                        if (row.Cells["EmployeeID"] != null)
                        {
                            
                            var cellVal = row.Cells["EmployeeID"].Value ?? row.Cells["employee_id"]?.Value;
                            if (cellVal != null && int.TryParse(cellVal.ToString(), out int rowId) && rowId == id)
                            {
                                row.Selected = true;
                                dgvEmployees.FirstDisplayedScrollingRowIndex = row.Index;
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching employee: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            
            if (!int.TryParse(txtEmployeeID.Text.Trim(), out int id))
            {
                MessageBox.Show("Enter a valid integer for Employee ID.", "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmployeeID.Focus();
                return;
            }

            
            var first = txtFirstName.Text.Trim();
            var last = txtLastName.Text.Trim();
            var dept = txtDepartment.Text.Trim();
            if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last) || string.IsNullOrWhiteSpace(dept))
            {
                MessageBox.Show("First name, Last name and Department cannot be empty.", "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate salary
            if (!decimal.TryParse(txtSalary.Text.Trim(), out decimal salary))
            {
                MessageBox.Show("Enter a valid number for Salary.", "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalary.Focus();
                return;
            }

            try
            {
               
                if (_repo.Exists(id))
                {
                    MessageBox.Show($"Employee with ID {id} already exists.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var emp = new Employee
                {
                    Employee_ID = id,
                    First_Name = first,
                    Last_Name = last,
                    Department = dept,
                    Salary = salary
                };

                _repo.Add(emp);

                MessageBox.Show("Employee added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                txtEmployeeID.Text = "";
                txtFirstName.Text = "";
                txtLastName.Text = "";
                txtDepartment.Text = "";
                txtSalary.Text = "";

                
                txtEmployeeID.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding employee: " + ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
