using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalcEngineV2
{
    public class Div
    {
        //I'll need to do the text box connections and the type conversion

        //I'll need to call the method from hmmmm these are things that go on the form.cs file arn' they.
        // A Division method takes to gives one.
        public int DivideIt(int firstNumber, int secondNumber)
        {
            int result = 0; //seting a result to hold our product
            result = firstNumber / secondNumber; //Divide the two numbers
            return result; //returning the result
        }

        public int GetRemainder(int firstNumber, int secondNumber)
        {
            int result = 0; //seting a result to hold our product
            result = firstNumber % secondNumber; //Divide the two numbers
            return result; //returning the result
        }
    }
}
