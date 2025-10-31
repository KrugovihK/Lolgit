using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practic15V1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            saveFileDialog1.Filter = "Text files(*.txt) | *.txt";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "ИСиП")
            {
                label5.Text = "Вопрос 1: Вы умеете обращаться с ПК?";
                label6.Text = "Вопрос 2: Насколько ПК влияет на вашу жизнь?";
                label7.Text = "Вопрос 3: Как вы относитесь к развитии информационных технологий?";
            }
            else if (comboBox1.Text == "ОИБ")
            {
                label5.Text = "Вопрос 1: Почему вы выбрали эту специальность?";
                label6.Text = "Вопрос 2: Умете ли вы сёрфить в интернете?";
                label7.Text = "Вопрос 3: Сколько фильмов про хакеров вы посмотрели?";
            }
            else if (comboBox1.Text == "ПД")
            {
                label5.Text = "Вопрос 1: Сдавали ли вы обществознание, как дополнительный предмет?";
                label6.Text = "Вопрос 2: Читали ли вы конституцию РФ?";
                label7.Text = "Вопрос 3: Как вы относитесь к правоохраниетельным органам?";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = saveFileDialog1.ShowDialog();
            if (result == DialogResult.Cancel) return;
            string answer = "Вот они ваши ответы, так ведь?: " + label2.Text + ": " + textBox1.Text + "\n" + label4.Text + ": " + comboBox1.Text + "\n" + label5.Text + "\n" + textBox2.Text + "\n" + label6.Text + "\n" + textBox3.Text + "\n" + label7.Text + "\n" + textBox4.Text;
            string name = "Анкета " + textBox1 + " дата";
            System.IO.File.WriteAllText(name, answer);
        }
    }
}
