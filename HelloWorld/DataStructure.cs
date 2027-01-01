using System;
using System.Collections.Generic;

namespace HelloWorld;

public class DataStructure
{
  string[] myGroceryArray = new string[2];

  
//we use () because we are creating a new instance of the List class.
  List<string> myGroceryList = new List<string>();
  List<string> myGroceryList2 = new List<string>();

  IEnumerable<string> myGroceryIEnumerable = new List<string>();
  string[,] multiDimensionalArray ={
    {
      "apples", "bananas"
    },
    {
      "oranges", "grapes"
    },
    {
      "pears", "kiwi"
    }
  };

  // with 2 commas we have an array of array of arrays, which is a 3D array.
  string[,,] threeDimensionalArray ={
    {
      {"apples", "bananas"},
      {"oranges", "grapes"},
      {"pears", "kiwi"}
      
    },
    {
      {"pears", "kiwi"},
      {"mangoes", "pineapple"},
      {"watermelon", "cantaloupe"}
    }
  };
    
    Dictionary<string, float> myGroceryPrices = new Dictionary<string, float>();
    Dictionary<string,object> myGroceryPrices2 = new Dictionary<string, object>();  


private void AddGroceryItems()
  {
    myGroceryArray[0] = "Apples";
    myGroceryArray[1] = "Bananas"; 

    myGroceryList.Add("Apples");
    myGroceryList.Add("Bananas"); 
    myGroceryList.Add("Oranges");

 
    myGroceryIEnumerable = myGroceryList;
    myGroceryList2= myGroceryIEnumerable.ToList(); //convert to list

  
  }

  private void addItemsToDictionary()
  {
    myGroceryPrices["Apples"] = 1.24f;
    myGroceryPrices["Bananas"] = 2.50f;
    myGroceryPrices["Oranges"] = 3.00f;
  }

public Dictionary<string, float> getGroceryPrices()
  {
    return myGroceryPrices;
  }
  //TODO: refractor this method to print the multi-dimensional array using a for loop instead of hardcoding the indexes.  
  private void printmultiDimensionalArraySingle()
  {
    Console.WriteLine(multiDimensionalArray[0, 0]);
    Console.WriteLine(multiDimensionalArray[0, 1]);
    Console.WriteLine(multiDimensionalArray[1, 0]);
    Console.WriteLine(multiDimensionalArray[1, 1]);
    Console.WriteLine(multiDimensionalArray[2, 0]);
    Console.WriteLine(multiDimensionalArray[2, 1]); 
  }
  private void printthreeDimensionalArraySingle()
  {
    Console.WriteLine(threeDimensionalArray[0, 0, 0]);
    Console.WriteLine(threeDimensionalArray[0, 0, 1]);
    Console.WriteLine(threeDimensionalArray[0, 1, 0]);
    Console.WriteLine(threeDimensionalArray[0, 1, 1]);
    Console.WriteLine(threeDimensionalArray[1, 0, 0]);
    Console.WriteLine(threeDimensionalArray[1, 0, 1]);
    Console.WriteLine(threeDimensionalArray[1, 1, 0]);
    Console.WriteLine(threeDimensionalArray[1, 1, 1]); 
  }


  public void printGroceryItems()
  {
    AddGroceryItems();
    Console.WriteLine("Grocery Items in Array:");
    foreach (string item in myGroceryArray)
    {
      Console.WriteLine(item);
    }

    Console.WriteLine("Grocery Items in List:");
    foreach (string item in myGroceryList)
    {
      Console.WriteLine(item);
    }
  }

}
