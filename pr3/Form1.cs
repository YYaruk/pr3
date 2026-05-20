using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            //Ввод данных
            double x = Convert.ToDouble(textBoxX.Text);
            double a = Convert.ToDouble(textBoxA.Text);

            // Выбор функции f(x)
            double fx = 0;

            if (radioButton1.Checked)
                fx = Math.Sinh(x);

            else if (radioButton2.Checked)
                fx = x * x;

            else if (radioButton3.Checked)
                fx = Math.Exp(x);

            // Вычисление результата
            double y;

            if ((Math.Abs(x) > 1) && (Math.Abs(x) < 3))
            {
                y = ((a * x * x + 2) / (x * x + 1)) * fx;
            }
            else if (Math.Abs(x) >= 3)
            {
                y = a * a + fx;
            }
            else
            {
                y = (a * x * fx) / (x * x + 1);
            }

            // Вывод результата
            textBoxResult.Text = "Результаты программы" + Environment.NewLine;
            textBoxResult.Text += "Работу выполнил Паншин Я.С Вариант 16" + Environment.NewLine;
            textBoxResult.Text += "x = " + x.ToString() + Environment.NewLine;
            textBoxResult.Text += "a = " + a.ToString() + Environment.NewLine;
            textBoxResult.Text += "f(x) = " + fx.ToString() + Environment.NewLine;

            textBoxResult.Text += "y = " + y.ToString();
        }
    }
}
