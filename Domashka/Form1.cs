using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Domashka
{
    public partial class Form1 : Form
    {

        private int vrema = 10;
        private int cliki = 0;
        private bool igra = false;

        public Form1()
        {
            InitializeComponent();
            label1.Text = $"Время: {vrema}";
            label2.Text = $"Нажатий: {cliki}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!igra)
            {

                igra = true;
                timer1.Start();
            }

            cliki++;
            label1.Text = $"Время: {vrema}";
            label2.Text = $"Нажатий: {cliki}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            vrema = 10;
            cliki = 0;
            igra = false;
            button1.Enabled = true;
            label1.Text = $"Время: {vrema}";
            label2.Text = $"Нажатий: {cliki}";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            vrema--;
            label1.Text = $"Время: {vrema}";
            label2.Text = $"Нажатий: {cliki}";

            if (vrema <= 0)
            {
                timer1.Stop();
                button1.Enabled = false;
                MessageBox.Show($"Ваш результат: {cliki} кликов");
            }
        }
    }
}
