using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculater
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
        }

        double num1, num2, result;
        char op;
        private void button14_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            textBox1.Text = (textBox1.Text + "3");
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            textBox1.Text = (textBox1.Text + "0");
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            else if (!textBox1.Text.Contains("."))
            {
            textBox1.Text = (textBox1.Text + ".");
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            textBox1.Text = (textBox1.Text + "1");
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            textBox1.Text = (textBox1.Text + "2");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            textBox1.Text = (textBox1.Text + "4");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            textBox1.Text = (textBox1.Text + "5");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            textBox1.Text = (textBox1.Text + "6");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            textBox1.Text = (textBox1.Text + "7");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            textBox1.Text = (textBox1.Text + "8");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            textBox1.Text = (textBox1.Text + "9");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                button13.Enabled=false;
            }
            else if (textBox1.Text == "")
            {
                button13.Enabled = false;
            }
            else
            {
                num1 = Convert.ToDouble(textBox1.Text);
                op = '+';
                label1.Text = ("+");
                textBox1.Clear();
            }
            button13.Enabled=true;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                button9.Enabled = false;
            }
            else if (textBox1.Text == "")
            {
                button9.Enabled = false;
            }
            else
            {
                num1 = Convert.ToDouble(textBox1.Text);
                op = '-';
                label1.Text = ("-");
                textBox1.Clear();
            }
            button9.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                button5.Enabled = false;
            }
            else if (textBox1.Text == "")
            {
                button5.Enabled = false;
            }
            else
            {
                num1 = Convert.ToDouble(textBox1.Text);
                op = '*';
                label1.Text = ("x");
                textBox1.Clear();
            }
            button5.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                button4.Enabled = false;
            }
            else if (textBox1.Text == "")
            {
                button4.Enabled = false;
            }
            else
            {
                num1 = Convert.ToDouble(textBox1.Text);
                op = '/';
                label1.Text = ("/");
                textBox1.Clear();
            }
            button4.Enabled = true;
        }

        private void button18_Click(object sender, EventArgs e)
        {
            try
            {
                num2 = Convert.ToDouble(textBox1.Text);
                switch (op)
                {
                    case '+':
                        result = num1 + num2;
                        break;
                    case '-':
                        result = num1 - num2;
                        break;
                    case '*':
                        result = num1 * num2;
                        break;
                    case '/':
                        result = num1 / num2;
                        break;
                    
                }
                
                textBox1.Text = Convert.ToString(result);
                label1.Text = "";
            }
            catch {
                textBox1.Text = "Error";
                label1.Text = "";
            }
            num1 = 0;
            num2 = 0;
            op = (char)0;
            result = 0;


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Error")
            {
                textBox1.Clear();
            }
            else if (string.Compare(textBox1.Text, " ") > 0)
            {
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            label1.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.BackColor == Color.White)
            {
                button1.Text = ("Light\nMode");
                this.BackColor = Color.Black;  
                textBox1.BackColor = Color.Black;
                button1.BackColor = Color.DimGray;
                button2.BackColor = Color.DimGray;
                button3.BackColor = Color.DimGray;
                button4.BackColor = Color.DimGray;
                button5.BackColor = Color.DimGray;
                button6.BackColor = Color.DimGray; 
                button7.BackColor = Color.DimGray;
                button8.BackColor = Color.DimGray; 
                button9.BackColor = Color.DimGray;
                button10.BackColor = Color.DimGray;
                button11.BackColor = Color.DimGray;
                button12.BackColor = Color.DimGray;
                button13.BackColor = Color.DimGray;
                button14.BackColor = Color.DimGray;
                button15.BackColor = Color.DimGray;
                button16.BackColor = Color.DimGray;
                button20.BackColor = Color.DimGray;
                button18.BackColor = Color.DimGray;
                button19.BackColor = Color.DimGray;
                textBox1.ForeColor = Color.White;
                label1.ForeColor = Color.White;
                button1.ForeColor = Color.White;
                button6.ForeColor = Color.White;
                button7.ForeColor = Color.White;
                button8.ForeColor = Color.White;
                button10.ForeColor = Color.White;
                button11.ForeColor = Color.White;
                button12.ForeColor = Color.White;
                button14.ForeColor = Color.White;
                button15.ForeColor = Color.White;
                button16.ForeColor = Color.White;
                button19.ForeColor = Color.White;
                button20.ForeColor = Color.White;
                
            }
            else if (this.BackColor == Color.Black)
            {
                button1.Text = ("Dark\nMode");
                this.BackColor = Color.White;
                textBox1.BackColor = Color.White;
                button1.BackColor = Color.WhiteSmoke;
                button2.BackColor = Color.WhiteSmoke;
                button3.BackColor = Color.WhiteSmoke;
                button4.BackColor = Color.WhiteSmoke;
                button5.BackColor = Color.WhiteSmoke;
                button6.BackColor = Color.WhiteSmoke;
                button7.BackColor = Color.WhiteSmoke;
                button8.BackColor = Color.WhiteSmoke;
                button9.BackColor = Color.WhiteSmoke;
                button10.BackColor = Color.WhiteSmoke;
                button11.BackColor = Color.WhiteSmoke;
                button12.BackColor = Color.WhiteSmoke;
                button13.BackColor = Color.WhiteSmoke;
                button14.BackColor = Color.WhiteSmoke;
                button15.BackColor = Color.WhiteSmoke;
                button16.BackColor = Color.WhiteSmoke;
                button20.BackColor = Color.WhiteSmoke;
                button18.BackColor = Color.WhiteSmoke;
                button19.BackColor = Color.WhiteSmoke;
                textBox1.ForeColor = Color.Black;
                label1.ForeColor = Color.Black;
                button1.ForeColor = Color.Black;
                button6.ForeColor = Color.Black;
                button7.ForeColor = Color.Black;
                button8.ForeColor = Color.Black;
                button10.ForeColor = Color.Black;
                button11.ForeColor = Color.Black;
                button12.ForeColor = Color.Black;
                button14.ForeColor = Color.Black;
                button15.ForeColor = Color.Black;
                button16.ForeColor = Color.Black;
                button19.ForeColor = Color.Black;
                button20.ForeColor = Color.Black;

            }
        }
    }
}
