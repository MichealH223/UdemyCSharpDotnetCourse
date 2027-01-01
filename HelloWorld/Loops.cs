using System;

namespace HelloWorld;

public class Loops
{

  public void ForLoopVsForeach()
  {
   var startTime = DateTime.Now;
   for (int i = 0; i < 1000000; i++)
   {
     var x = i * 2;
   }
   var endTime = DateTime.Now;
   Console.WriteLine($"For loop time: {endTime - startTime}"); 

   foreach (var i in Enumerable.Range(0, 1000000))
   {
     var x = i * 2;
   }
   var endTimeForeach = DateTime.Now;
   Console.WriteLine($"Foreach loop time: {endTimeForeach - startTime}");
  }

}
