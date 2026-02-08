using CalcEngineV2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ClassCalc
{
    public partial class ClassCalc : Form
    {
        Add object_add = new Add();
        Mult object_multi = new Mult();
        Div object_div = new Div();
        Diff object_diff = new Diff();
        //Clear object_clear = new Clear();

        public ClassCalc()
        {
            InitializeComponent();

        }

        private void button_Click_Add(object sender, EventArgs e)
        {
            //Zeros the Remainder
            Remainder.Text = "0";

            // Get the numbers from the text boxes
            int firstNumber = int.Parse(FirstNumber.Text);
            int secondNumber = int.Parse(SecondNumber.Text);
            // Use the ADD class to add the numbers
            int sum = object_add.AddEmUp(firstNumber, secondNumber);
            // Display the result in the OutcomeT text box
            Outcome.Text = sum.ToString();
        }

        private void button_Click_Diff(object sender, EventArgs e)
        {
            //Zeros the Remainder
            Remainder.Text = "0";

            // Get the numbers from the text boxes
            int firstNumber = int.Parse(FirstNumber.Text);
            int secondNumber = int.Parse(SecondNumber.Text);
            // Use the Diff class to add the numbers
            int difference = object_diff.SubtractEm(firstNumber, secondNumber);
            // Display the result in the OutcomeT text box
            Outcome.Text = difference.ToString();
        }




        private void button_Click_Multi(object sender, EventArgs e)
        {
            //Zeros the Remainder
            Remainder.Text = "0";

            // Get the numbers from the text boxes
            int firstNumber = int.Parse(FirstNumber.Text);
            int secondNumber = int.Parse(SecondNumber.Text);
            // Use the GetTheProduct class to add the numbers
            int product = object_multi.GetTheProduct(firstNumber, secondNumber);
            // Display the result in the SumNumberT text box
            Outcome.Text = product.ToString();
        }

  

        private void button_Click_Div(object sender, EventArgs e)
        {
            // Get the numbers from the text boxes
            int firstNumber = int.Parse(FirstNumber.Text);
            int secondNumber = int.Parse(SecondNumber.Text);
            // Use the Divide it class and the Remainder class to divide the numbers
            int dividing = object_div.DivideIt(firstNumber, secondNumber);
            // Display the result in the Outcome text box
            Outcome.Text = dividing.ToString();

            int remainder = object_div.GetRemainder(firstNumber, secondNumber);
            //Display the result in the Remainder text box
            Remainder.Text = remainder.ToString();
        }


        private void button_Click_Clear(object sender, EventArgs e)
        {
           // String firstNumber = FirstNumber);
           // int secondNumber = int.Parse(SecondNumber.Text);
           // int outcomeNumber = int.Parse(FirstNumber.Text);
           // int remainderNumber = int.Parse(FirstNumber.Text);
           //Use the Clear class to clear the text boxes
           // object_clear.ClearEmUp(firstNumber, secondNumber, outcomeNumber, remainderNumber);
          
           // Clear the text boxes by setting their text to an empty string.
            FirstNumber.Text = "0";
            SecondNumber.Text = "0";
            Outcome.Text = "0";
            Remainder.Text = "0";

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }


        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

    }
}
