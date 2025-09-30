using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EncryptTool
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            //kiem tra xem da chon item nao chua, neu chua thi bao loi
            if(cbMenu.SelectedItem == null || string.IsNullOrEmpty(txtInput.Text))
            {
                MessageBox.Show("Must not null!!", "Alert");
                return;
            }
                //khai bao bien choice luu item da chon
                string choice = cbMenu.SelectedItem.ToString();
                
                switch (choice)
                    {
                        case "ASCII":
                            //reset truoc vong lap tranh gay dinh chum rac roi
                            txtOutput.Text = "";
                            foreach(char c in txtInput.Text)
                                {
                                    int ascii = (int)c; // lay ma ascii
                                    // dung += trong nay se lam hieu suat kem neu co 1000 ky tu, thay vao do dung string builder
                                    txtOutput.Text += ascii.ToString() + " ";
                                }
                            break;
                        case "Hex":
                    txtOutput.Text = "";
                    foreach(char c in txtInput.Text){
                        int ascii = (int)c;
                        txtOutput.Text += ascii.ToString("X2") + " "; // dinh dang hex, 2 chu so
                    }
                            break;
                        case "Binary":
                    txtOutput.Text = "";
                    foreach (char c in txtInput.Text)
                    {
                        int ascii = (int)c;
                        txtOutput.Text += Convert.ToString(ascii, 2).PadLeft(8, '0') + " ";
                    }
                    break;
                        case "Base64":
                    txtOutput.Text = "";
                    txtOutput.Text = Convert.ToBase64String(Encoding.UTF8.GetBytes(txtInput.Text));
                    break;
                        default:
                        txtOutput.Text = "Get out";
                            break;
                    }
            
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            //mac dinh chon item dau tien
            cbMenu.SelectedIndex = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtInput.Text = "";
            txtOutput.Text = "";
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtOutput.Text))
            {
                Clipboard.SetText(txtOutput.Text);
                MessageBox.Show("Copied to clipboard!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Nothing to copy!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
