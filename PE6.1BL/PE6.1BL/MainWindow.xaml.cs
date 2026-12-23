using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        delegate int Operation(int i, int j);

        static int Summa(int x, int y) => x + y;
        static int Subtract(int x, int y) => x - y;
        static int Multiply(int x, int y) => x * y;
        static int Divide(int x, int y) => x / y;

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);

            Operation op = new Operation(Summa);
            int result = op(num1, num2);
            textBox3.Text = "Сумма: " + result;
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);

            Operation op = new Operation(Subtract);
            int result = op(num1, num2);
            textBox4.Text = "Разность: " + result;
        }

        private void button3_Click(object sender, RoutedEventArgs e)
        {
            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);

            Operation op = new Operation(Multiply);
            int result = op(num1, num2);
            textBox5.Text = "Произведение: " + result;
        }

        private void button4_Click(object sender, RoutedEventArgs e)
        {
            int num1 = Convert.ToInt32(textBox1.Text);
            int num2 = Convert.ToInt32(textBox2.Text);

            Operation op = new Operation(Divide);
            int result = op(num1, num2);
            textBox6.Text = "Частное: " + result;
        }
    }
}