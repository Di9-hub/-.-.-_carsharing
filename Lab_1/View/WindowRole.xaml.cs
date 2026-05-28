using Lab_1.Helper;
using Lab_1.Model;
using Lab_1.ViewModel;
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
using System.Windows.Shapes;

namespace Lab_1.View
{
    
    public partial class WindowRole : Window
    {
        RoleViewModel vmRole = new RoleViewModel();
        public WindowRole()
        {
            InitializeComponent();
            DataContext = new RoleViewModel();    
        }
    }
}
