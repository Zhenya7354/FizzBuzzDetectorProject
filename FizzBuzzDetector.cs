using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FizzBuzzDetectorProject
{
    class FizzBuzzDetector
    {
        private StringBuilder outputString = new StringBuilder();
        private StringBuilder wordBuffer = new StringBuilder();
        private int wordCounter = 0;
        private int coincidenceCounter = 0;
        private bool hasLetterOrDigit = false;
        public FizzBuzzResult getOverlappings(string inputString)
        {

            foreach (char ch in inputString)
            {
                if (char.IsWhiteSpace(ch))
                {
                    AppendProcessedWord();
                    outputString.Append(ch);
                }
                else
                {
                    wordBuffer.Append(ch);
                    if (char.IsLetterOrDigit(ch))
                    {
                        hasLetterOrDigit = true;
                    }
                }
            }
            AppendProcessedWord();
            var result = new FizzBuzzResult
            {
                Count = coincidenceCounter,
                Value = outputString.ToString()
            };
            ResetDetector();
            return result;
        }
        private void ResetDetector()
        {
            outputString.Clear();
            wordBuffer.Clear();
            wordCounter = default;
            coincidenceCounter = default;
            hasLetterOrDigit = default;
        }
        private void AppendProcessedWord()
        {
            if (wordBuffer.Length > 0 && hasLetterOrDigit)
            {
                wordCounter++;

                if (wordCounter % 3 == 0 && wordCounter % 5 == 0)
                {
                    outputString.Append(FizzBuzzVariables.FizzBuzz);
                    coincidenceCounter++;
                }
                else if (wordCounter % 3 == 0)
                {
                    outputString.Append(FizzBuzzVariables.Fizz);
                    coincidenceCounter++;
                }
                else if (wordCounter % 5 == 0)
                {
                    outputString.Append(FizzBuzzVariables.Buzz);
                    coincidenceCounter++;
                }
                else
                {
                    outputString.Append(wordBuffer);
                }
            }
            else if (wordBuffer.Length > 0 && !hasLetterOrDigit)
            {
                outputString.Append(wordBuffer);
            }
            wordBuffer.Clear();
            hasLetterOrDigit = false;
        }
    }
}
