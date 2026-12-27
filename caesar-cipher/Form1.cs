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

namespace caesar_cipher
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_encrypt_Click(object sender, EventArgs e)
        {
            int key;
            if (TryReadInput(txt_plain_text, "please enter plain text to encrypt!", out key))
                txt_encrypted_text.Text = CaesarCipher.Encrypt(txt_plain_text.Text, key);
        }

        private void btn_decrypt_Click(object sender, EventArgs e)
        {
            int key;
            if (TryReadInput(txt_encrypted_text, "please enter encrypted text to decrypt!", out key))
                txt_decrypted_text.Text = CaesarCipher.Decrypt(txt_encrypted_text.Text, key);
        }

        private bool TryReadInput(TextBox source, string emptyTextMessage, out int key)
        {
            key = 0;

            if (string.IsNullOrWhiteSpace(source.Text))
                return Reject(source, emptyTextMessage);

            if (!int.TryParse(txt_shift.Text, out key))
                return Reject(txt_shift, "please enter a whole number as the shift value");

            return true;
        }

        private static bool Reject(TextBox field, string message)
        {
            MessageBox.Show(message);
            field.Focus();
            return false;
        }
    }
}
