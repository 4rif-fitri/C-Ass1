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
    public partial class FormCheckOut : Form
    {
        private string name;
        private string pass;
        private Form1 previousForm;

        public FormCheckOut(string name, string pass, List<string> list, Form1 form)
        {
            InitializeComponent();
            this.name = name;
            this.pass = pass;
            previousForm = form;

            foreach (var l in list)
            {
                listBoxOrder.Items.Add(l);
            }

            //foreach (var l in list)
            //{
            //    checkedListBoxLeft.Items.Add(l);
            //}
        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            foreach (var item in checkedListBoxLeft.CheckedItems.Cast<object>().ToList()){
                checkedListBoxRight.Items.Add(item);
                checkedListBoxLeft.Items.Remove(item);
            }
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            foreach (var item in checkedListBoxRight.CheckedItems.Cast<object>().ToList())
            {
                checkedListBoxLeft.Items.Add(item);
                checkedListBoxRight.Items.Remove(item);
            }
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {
            foreach (RadioButton rc in gbPayment.Controls)
            {
                if (rc.Checked)
                {
                    MessageBox.Show($"Awak Pilih {rc.Text}");
                    return;
                }
            }
            MessageBox.Show("Upss Sila Pilih Payment Mode");
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            previousForm.Show();
        }
    }
}
