using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; 
namespace Students
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("Data.txt");
            string line = sr.ReadToEnd();
            sr.Close();
            if (line.Contains(txtID.Text + ";"))
            {
                MessageBox.Show("Sorry The ID already exists .");
                txtID.Focus();
                txtID.SelectAll();
            }
            else if (txtName.Text == "" || txtAdress.Text == "" || txtPhone.Text == "")
            {
                MessageBox.Show("Please Enter All Data .");
            }
            else {  
            StreamWriter sw = new StreamWriter("Data.txt", true);
                    string strData = txtID.Text + ";"
                                   + txtName.Text + ";"
                                   + txtAdress.Text + ";"
                                   + txtPhone.Text;

                    sw.WriteLine(strData);
                    sw.Close();
                    MessageBox.Show("The Student has been added.");

                    foreach (Control c in this.Controls)
                    {
                        if (c is TextBox)
                        {
                            c.Text = "";
                        }
                    }
                    }
            txtID.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtID.Text != "")
            {
                StreamReader sr = new StreamReader("Data.txt");
                string readLine = "";
                bool found = false;

                do
                {
                    readLine = sr.ReadLine();
                     
                    if (readLine != null)
                    {
                        string[] Data = readLine.Split(';');
                        if (Data[0] == txtID.Text)
                        {
                            txtID.Text = Data[0];
                            txtName.Text = Data[1];
                            txtAdress.Text = Data[2];
                            txtPhone.Text = Data[3];
                            found = true;
                            break; 
                        } 
                    }
                } while (readLine != null); 
                sr.Close();
                if (!found) { MessageBox.Show("Not found is ID "); txtID.Focus(); txtID.SelectAll(); }
            }
            else { MessageBox.Show("Please Enter The ID "); }
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form showAll = new Form();
            TextBox textBox = new TextBox();
            showAll.StartPosition = FormStartPosition.CenterScreen;
            showAll.Font = this.Font;
            showAll.Size = this.Size;
            showAll.Text = "All Data";
            textBox.Multiline = true;
            textBox.Dock = DockStyle.Fill;
            showAll.Controls.Add(textBox);

            StreamReader sr = new StreamReader("Data.txt");
            string textbox = sr.ReadToEnd();
            sr.Close();
            textBox.Text = textbox;
            showAll.ShowDialog();

        }
    }
}
