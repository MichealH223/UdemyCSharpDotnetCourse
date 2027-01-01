namespace HelloWorld;
public class Method
{
  int[] intsToCompress = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };


  public void getEvenNumbers()
  {
    foreach(var numbers in intsToCompress)
    {
      if(numbers % 2 == 0)
      {
        Console.WriteLine(numbers);
      }
    }
  }
}