using Gma.System.MouseKeyHook;
using System;
using System.Windows.Forms;

namespace overlaytest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }


        private IKeyboardMouseEvents _globalHook;

        private void Form1_Load(object sender, EventArgs e)
        {
            _globalHook = Hook.GlobalEvents(); 
            _globalHook.KeyDown += GlobalHook_KeyDown;
            timer1.Start();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            

        }

        private void GlobalHook_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert) // YOUR TOGGLE KEY IS CHANGED HERE
            {
                cuiPanel1.Visible = !cuiPanel1.Visible; 
            }
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _globalHook.KeyDown -= GlobalHook_KeyDown;
            _globalHook.Dispose();
        }

        private void siticonePictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (guna2GradientButton1.Checked == true)
            {
                cuiPanel3.Visible = true;
                cuiPanel5.Visible = false;
                cuiPanel4.Visible = false;
                cuiPanel6.Visible = false;
                cuiPanel3.BringToFront();
            }
            if (guna2GradientButton2.Checked == true)
            {
                cuiPanel3.Visible = false;
                cuiPanel5.Visible = false;
                cuiPanel4.Visible = true;
                cuiPanel6.Visible = false;
                cuiPanel4.BringToFront();
            }
            if (guna2GradientButton3.Checked == true)
            {
                cuiPanel3.Visible = false;
                cuiPanel5.Visible = true;
                cuiPanel4.Visible = false;
                cuiPanel6.Visible = false;
                cuiPanel5.BringToFront();
            }
            if (guna2GradientButton4.Checked == true)
            {
                cuiPanel3.Visible = false;
                cuiPanel5.Visible = false;
                cuiPanel4.Visible = false;
                cuiPanel6.Visible = true;
                cuiPanel6.BringToFront();
            }
            timer1.Start();
        }
    }
}
