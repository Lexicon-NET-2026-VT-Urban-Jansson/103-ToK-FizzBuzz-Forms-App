using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace FizzBuzz_Forms_App
{
    public partial class Form1 : Form
    {
        private static string RunFizzBuzz()
        {
            string s;
            string txt = "";
            for (int i = 1; i <= 100; i++)
            {
                s  = i % 3 == 0 ? "Fizz" : "";
                s += i % 5 == 0 ? "Buzz" : "";

                txt += s == "" ? i.ToString(): s;
                txt += Environment.NewLine;
            }
            return txt; 
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void BtnRunFizzBuzz_Click(object sender, EventArgs e)
        {
            TxtBoxOutput.Text = RunFizzBuzz();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
