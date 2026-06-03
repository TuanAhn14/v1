using v1.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace v1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private HRMContext db = new HRMContext();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            cboDepartment.ItemsSource = db.Departments.ToList();
            cboDepartment.DisplayMemberPath = "Name";
            cboDepartment.SelectedValuePath = "Id";
            dgvEmployeeInfo.ItemsSource = db.Employees.ToList();
        }

        private void dgvEmployeeInfo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Employee employee = (Employee)dgvEmployeeInfo.SelectedItem;
            if (employee != null)
            {
                txtCode.Text = employee.Code;
                txtFullName.Text = employee.FullName;
                dtpBirthDate.SelectedDate = employee.BirthDate;
                cboDepartment.SelectedValue = employee.Department.Id;

                txtCode.IsReadOnly = true;
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (txtCode.Text == "" || txtFullName.Text == "" || dtpBirthDate.SelectedDate == null || cboDepartment.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ dữ liệu");
                return;
            }

            if (db.Employees.Any(x => x.Code == txtCode.Text))
            {
                MessageBox.Show("Mã nhân viên đã tồn tại");
                return;
            }
            if (dtpBirthDate.SelectedDate > DateTime.Now)
            {
                MessageBox.Show("Ngày sinh không hợp lệ");
                return;
            }
            Employee employee = new()
            {
                Code = txtCode.Text,
                FullName = txtFullName.Text,
                BirthDate = dtpBirthDate.SelectedDate,
                DepartmentId = cboDepartment.SelectedValue.ToString()
            };
            db.Employees.Add(employee);
            try
            {
                db.SaveChanges();
                dgvEmployeeInfo.ItemsSource = db.Employees.ToList();
            }
            catch
            {
                MessageBox.Show("Không thêm được nhân viên");
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (txtCode.Text == "" || txtFullName.Text == "" || dtpBirthDate.SelectedDate == null || cboDepartment.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ dữ liệu");
                return;
            }
            if (dtpBirthDate.SelectedDate > DateTime.Now)
            {
                MessageBox.Show("Ngày sinh không hợp lệ");
                return;
            }

            Employee? employee = db.Employees.Find(txtCode.Text);
            if (employee != null)
            {
                employee.FullName = txtFullName.Text;
                employee.BirthDate = dtpBirthDate.SelectedDate;
                employee.DepartmentId = cboDepartment.SelectedValue.ToString();
            }
            ;
            try
            {
                db.SaveChanges();
                MessageBox.Show("Sửa thông tin nhân viên thành công");
                dgvEmployeeInfo.ItemsSource = db.Employees.ToList();
            }
            catch
            {
                MessageBox.Show("Không sửa được nhân viên");
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn xóa nhân viên này?", "Thông báo", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {
                Employee? employee = db.Employees.Find(txtCode.Text);
                if (employee != null)
                {
                    db.Employees.Remove(employee);
                }
                try
                {
                    db.SaveChanges();
                    dgvEmployeeInfo.ItemsSource = db.Employees.ToList();
                }
                catch
                {
                    MessageBox.Show("Không xóa được nhân viên");
                }
            }
        }

        private void btnStats_Click(object sender, RoutedEventArgs e)
        {
            new Window1().ShowDialog();
        }
    }
}
