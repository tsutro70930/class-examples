using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalcEngineV2
{
    public class Mult
    {
        // A multiplying method takes to gives one.
        public int GetTheProduct(int firstNumber, int secondNumber)
        {
            int result = 0; //seting a result to hold our product
            result = firstNumber * secondNumber; //multiplying the two numbers
            return result; //returning the result
        }
    }
}
