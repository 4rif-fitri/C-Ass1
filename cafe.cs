using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ass1
{
    public partial class cafe : Form
    {
        public cafe()
        {
            InitializeComponent();
            inpPass.PasswordChar = '*';
            picBoxImg.Image = imgListCafe.Images[0];
        }

        int index = 1;

        private void btnNext_Click(object sender, EventArgs e)
        {
            index = (index + 1) % imgListCafe.Images.Count;
            picBoxImg.Image = imgListCafe.Images[index];
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            index = (index - 1 + imgListCafe.Images.Count) % imgListCafe.Images.Count;
            picBoxImg.Image = imgListCafe.Images[index];
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        bool isRed = false;

        private void btnColor_Click(object sender, EventArgs e)
        {
            if (!isRed)
            {
                isRed = true;
                this.BackColor = Color.Red;
            }
            else
            {
                isRed = false;
                this.BackColor = Color.White;
            }
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string name = inpName.Text.Trim();
            string pass = inpPass.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Name dan Password Kossong");
                return;
            }
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name Kossong");
                return;
            }
            if (string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Password Kossong");
                return;
            }

            this.Hide();
            Form1 form = new Form1(name, pass);
            form.Show();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            inpName.Text = null;
            inpPass.Text = null;
        }
    }
}
