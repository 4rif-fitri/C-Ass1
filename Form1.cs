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
    public partial class Form1 : Form
    {
        private string name;
        private string pass;
        public Form1(string name, string pass)
        {
            InitializeComponent();
            this.name = name;
            this.pass = pass;
        }

        private void btnGetFood_Click(object sender, EventArgs e)
        {
            listBoxFood.Items.Clear();
            CheckBox[] array = { 
                checkBox1,
                checkBox2,
                checkBox3,
                checkBox4,
                checkBox5,
            };
            foreach (CheckBox item in array){
                if (item.Checked){
                    listBoxFood.Items.Add(item.Text);
                }
            }
        }

        private void btnGetHot_Click(object sender, EventArgs e)
        {
            listBoxHot.Items.Clear();

            foreach(var item in listHot.CheckedItems)
            {
                listBoxHot.Items.Add(item);
            }
        }

        private void btnGetIce_Click(object sender, EventArgs e)
        {
            listBoxIce.Items.Clear();

            foreach (var item in checkedListBox2.CheckedItems)
            {
                listBoxIce.Items.Add(item);
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (
                listBoxIce.Items.Count == 0 &&
                listBoxHot.Items.Count == 0 &&
                listBoxFood.Items.Count == 0
                ){
                MessageBox.Show("Upss Sila Pilih Sesuatu");
                return;
            }
    List<string> list = new List<string>();

    foreach (var item in listBoxFood.Items)
    {
        list.Add(item.ToString());
    }

    foreach (var item in listBoxHot.Items)
    {
        list.Add(item.ToString());
    }

    foreach (var item in listBoxIce.Items)
    {
        list.Add(item.ToString());
    }

            this.Hide();
            FormCheckOut form = new FormCheckOut(name, pass, list, this);
            form.Show();
        }

        private void listHot_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
