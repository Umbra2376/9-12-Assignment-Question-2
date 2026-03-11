using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _9_12_Assignment_Question_2
{
    public partial class Calculator : Form
    {
        double value1, value2, answer;
        string operation;
        public Calculator()
        {
            InitializeComponent();
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (lblValues.Text == "0")
            {
                lblValues.Text = "3";
            }
            else
            {
                lblValues.Text += "3";
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (lblValues.Text == "0")
            {
                lblValues.Text = "4";
            }
            else
            {
                lblValues.Text += "4";
            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (lblValues.Text == "0")
            {
                lblValues.Text = "5";
            }
            else
            {
                lblValues.Text += "5";
            }
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (lblValues.Text == "0")
            {
                lblValues.Text = "6";
            }
            else
            {
                lblValues.Text += "6";
            }
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (lblValues.Text == "0")
            {
                lblValues.Text = "7";
            }
            else
            {
                lblValues.Text += "7";
            }
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (lblValues.Text == "0")
            {
                lblValues.Text = "8";
            }
            else
            {
                lblValues.Text += "8";
            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (lblValues.Text == "0")
            {
                lblValues.Text = "9";
            }
            else
            {
                lblValues.Text += "9";
            }
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            if (lblValues.Text == "0")
            {
                lblValues.Text = "0";
            }
            else
            {
                lblValues.Text += "0";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            value1 = Convert.ToDouble(lblValues.Text);
            operation = "+";
            lblValues.Text += " + ";
            lblStore.Text = lblValues.Text;
            lblValues.Text = "0";
            btnDecimal.Enabled = true;
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            value1 = Convert.ToDouble(lblValues.Text);
            operation = "-";
            lblValues.Text += " - ";
            lblStore.Text = lblValues.Text;
            lblValues.Text = "0";
            btnDecimal.Enabled = true;
        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
            if (lblValues.Text == "0")
            {
                lblValues.Text = "0.";
            }
            else
            {
                lblValues.Text += ".";
            }
            btnDecimal.Enabled = false;
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            value1 = Convert.ToDouble(lblValues.Text);
            operation = "x";
            lblValues.Text += " x ";
            lblStore.Text = lblValues.Text;
            lblValues.Text = "0";
            btnDecimal.Enabled = true;
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            value1 = Convert.ToDouble(lblValues.Text);
            operation = "÷";
            lblValues.Text += " ÷ ";
            lblStore.Text = lblValues.Text;
            lblValues.Text = "0";
            btnDecimal.Enabled = true;
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            value2 = Convert.ToDouble(lblValues.Text);
            lblStore.Text += lblValues.Text;
            lblStore.Text += " = ";
            answer = 0;
            if (operation == "+")
            {
                answer = (value1 + value2);
            }
            if (operation == "-")
            {
                answer = (value1 - value2);
            }
            if (operation == "x")
            {
                answer = (value1 * value2);
            }
            if (operation == "÷")
            {
                answer = (value1 / value2);
            }
            lblValues.Text = Convert.ToString(answer);
            value1 = answer;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            btnDecimal.Enabled = true;
            lblValues.Text = "0";
            value1 = 0;
            value2 = 0;
            lblStore.Text = "";
        }

        private void btn2_Click(object sender, EventArgs e)
        { 
            if (lblValues.Text == "0")
            {
                lblValues.Text = "2";
            }
            else
            {
                lblValues.Text += "2";
            }
        }
        private void btn1_Click (object sender, EventArgs e)
        {
            if (lblValues.Text == "0")
            {
                lblValues.Text = "1";
            }
            else
            {
                lblValues.Text += "1";
            }
        }
    }
}
