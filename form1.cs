using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Code here runs as soon as the form opens
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Example event handler for a button click
            MessageBox.Show("Hello, World!");
        }
    }
}
