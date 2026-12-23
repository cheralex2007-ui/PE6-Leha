using System;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public delegate void Print(int Num);

        public class Utils
        {
            private Random r = new Random();

            public void Generate(int count, Print method)
            {
                for (int i = 0; i < count; i++)
                {
                    method(r.Next(10));
                }
            }
        }

        void Show(int output)
        {
            textBox1.Text += output + Environment.NewLine;
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            textBox1.Clear();

            Utils z = new Utils();
            Print metod = Show;
            int count = 5;

            z.Generate(count, metod);
        }
    }
}