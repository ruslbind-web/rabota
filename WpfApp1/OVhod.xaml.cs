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

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для OVhod.xaml
    /// </summary>
    public partial class OVhod : Window
    {
        public OVhod()
        {
            InitializeComponent();
        }

        

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(nomer.Text.Length > 0)
            {
                if (nomer.Text == "89517772233")
                {
                   Client1 client11 = new Client1();
                    client11.Show();
                    this.Close();
                }
                else if (nomer.Text == "89992005888")
                { 
                    Driver1 driver1 = new Driver1();
                    driver1.Show();
                    this.Close();
                }
                else if (nomer.Text == "89121245264")
                {
                    Admin1 admin1 = new Admin1();
                    admin1.Show();
                    this.Close();
                }
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}
