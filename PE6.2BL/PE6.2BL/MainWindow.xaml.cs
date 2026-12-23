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

        private delegate int IntOperat(int i, int j);
        private delegate double DblOperat(double i, double j);

        public class Mathem
        {
            public static int Summa(int x, int y) => x + y;
            public static int Subtract(int x, int y) => x - y;
            public static int Multiply(int x, int y) => x * y;
            public static double Divide(double x, double y) => x / y;
            public static double Power(double x, double y) => Math.Pow(x, y);
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);

            IntOperat op = Mathem.Summa;
            int result = op(num1, num2);
            textBox3.Text = "Сумма: " + result;
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);

            IntOperat op = Mathem.Subtract;
            int result = op(num1, num2);
            textBox4.Text = "Разность: " + result;
        }

        private void button3_Click(object sender, RoutedEventArgs e)
        {
            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);

            IntOperat op = Mathem.Multiply;
            int result = op(num1, num2);
            textBox5.Text = "Произведение: " + result;
        }

        private void button5_Click(object sender, RoutedEventArgs e)
        {
            double num1 = Convert.ToDouble(textBox1.Text);
            double num2 = Convert.ToDouble(textBox2.Text);

            DblOperat op = Mathem.Divide;
            double result = op(num1, num2);
            textBox7.Text = "Частное: " + result;
        }

        private void button6_Click(object sender, RoutedEventArgs e)
        {
            double num1 = Convert.ToDouble(textBox1.Text);
            double num2 = Convert.ToDouble(textBox2.Text);

            DblOperat op = Mathem.Power;
            double result = op(num1, num2);
            textBox8.Text = "Степень: " + result;
        }
    }
}