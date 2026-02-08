using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalcEngineV2
{
    public class Diff
    {
        public int SubtractEm(int firstNumber, int secondNumber)
        {
            int result = 0; //eeting a result to hold our difference.
            result = firstNumber - secondNumber; //Subtracting the two numbers
            return result; //returning the result
        }
    }
}
