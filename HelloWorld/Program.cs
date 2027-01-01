using System;

namespace HelloWorld
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");

            long myLongNumber = 9223372036854775807;
            Console.WriteLine(myLongNumber);
            short myShortNumber = 32767;
            Console.WriteLine(myShortNumber);
            float myFloatNumber = 3.14f;
            float myFloatNumber2 = 3.15F;
            Console.WriteLine(myFloatNumber2 - myFloatNumber);
            double myDoubleNumber = 3.14;
            double myDoubleNumber2 = 3.15d; 

            decimal myDecimalNumber = 3.14m;
            decimal myDecimalNumber2 = 3.15m;

            string myLongStringWithSymbols = "Hello World! @#$%^&*()_+";
            char myChar = 'A';
            
            bool myBool = true;
            
            Console.WriteLine(myDoubleNumber);

            chatGPT chatGpt = new chatGPT();
            int result = chatGpt.calculateTwoInt(5, 10);
           Console.WriteLine(result); 

            DataStructure myGrocery = new DataStructure();
            myGrocery.printGroceryItems();

            // C# is statically typed, so you cannot change the type of a variable once it has been declared.   

            //FOREACG  FOR LOOP VS FOREACH LOOP
            Loops loops = new Loops();
            Console.WriteLine("For loop vs Foreach loop");
            loops.ForLoopVsForeach();

            //METHODS 
            Method method = new Method();
            Console.WriteLine("Get even numbers from an array");
            method.getEvenNumbers();
        }
    }

  internal class chatGPT
  {
    public chatGPT()
        {
            //int result = calculateTwoInt(5, 10);
            //Console.WriteLine(result);
        }

    public int calculateTwoInt(int a, int b)
    {
      return a + b;
    }
  }
}