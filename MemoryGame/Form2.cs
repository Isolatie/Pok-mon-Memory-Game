using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MemoryGame
{
    public partial class Form2 : Form
    {
        public string PlayerName { get; private set; }  // Property to store the player's name

        public Form2()
        {
            InitializeComponent();
        }

        // OK button click event to save the player's name
        private void OkButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter a valid name.");
                return;
            }

            PlayerName = textBox1.Text;  // Save the name
            this.DialogResult = DialogResult.OK;  // Set the dialog result to OK
            this.Close();  // Close the form
        }
    }
}


