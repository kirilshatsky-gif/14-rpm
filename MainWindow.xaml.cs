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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _14
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenPrimer1_Click(object sender, RoutedEventArgs e)
        {
            Primer_1 window = new Primer_1();
            window.Show();
        }
        private void OpenPrimer2_Click(object sender, RoutedEventArgs e)
        {
            Primer_2 window = new Primer_2();
            window.Show();
        }
        private void OpenPrimer3_Click(object sender, RoutedEventArgs e)
        {
            Primer_3 window = new Primer_3();
            window.Show();
        }
        private void OpenPrimer4_Click(object sender, RoutedEventArgs e)
        {
            Primer_4 window = new Primer_4();
            window.Show();
        }
        private void OpenPrimer5_Click(object sender, RoutedEventArgs e)
        {
            Primer_5 window = new Primer_5();
            window.Show();
        }
        private void OpenOperation_Click(object sender, RoutedEventArgs e)
        {
            Operation window = new Operation();
            window.Show();
        }
    }
}
