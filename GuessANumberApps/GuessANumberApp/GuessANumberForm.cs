using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GuessANumberApp
{
    public partial class Guess : Form
    {
       static Random random = new Random();
        int numberRand=random.Next(1, 11);
        
        public Guess()
        {
            InitializeComponent();
        }

        private void buttonCheck_Click(object sender, EventArgs e)
        {
             int Guess=int.Parse(ToGuess.Text);
             if (Guess == numberRand)
             {
                 MessageBox.Show("Congratulations! You guessed the number.");
                richTextBoxCube.BackColor = Color.LightSteelBlue;
            }
            else if (Guess < numberRand)
            {
                MessageBox.Show("Too low! Try again.");
                richTextBoxCube.BackColor = Color.HotPink;
                richTextBoxCube.AppendText("Your guess is : " + Guess + "\n");
            }
            else
            {
                MessageBox.Show("too high, try again.");
                richTextBoxCube.BackColor = Color.DeepPink;
                richTextBoxCube.AppendText("Your guess is : " + Guess + "\n");
                
            }

        }
    }
}
