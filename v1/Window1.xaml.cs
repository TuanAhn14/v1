using v1.Models;
using System;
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
using System.Windows.Shapes;


namespace v1
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        { 
            using (HRMContext db = new HRMContext())
            {
                var stats = db.Employees.GroupBy(employee => employee.Department.Name)
                .Select(emp => new
                {
                    Name = emp.Key,
                    Count = emp.Count()
                }).ToList();
                dgvStats.ItemsSource = stats;
            }
        }
    }
}
