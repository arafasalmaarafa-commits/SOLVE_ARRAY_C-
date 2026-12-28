/*
int[] arr1 = { 10, 25, 30, 45,30 };
int target = 30;
int index = -1;
int Count =0;
for (int i = 0; i < arr1.Length; i++)
{
    if (arr1[i] == target)
    {
        index = i;
        Count++;
    }
}
Console.WriteLine(" count = " + Count);
Console.WriteLine(index != -1 ? $"Found at index : {index}" : "not found");
*/
//---------------------------------------------------------------
/*
int[] arr1 = { 10, 25, 30, 45, 30 };
int Largest  = 10;
int secondlargest = 10;
for (int i = 0; i < arr1.Length; i++)
{
    if (arr1[i] > Largest)
    {
        Largest = arr1[i];
    }
    else if (arr1[i] > secondlargest)
    {
        secondlargest = arr1[i];
    }
    else if (secondlargest > Largest)
    {
        Largest = secondlargest;
    }
}
Console.WriteLine("Largest = " + Largest + " SecondLargest = " + secondlargest);
*/
//-------------------------------------------------------------------
/*
int[] arr1 = { 50, 60, 40, 90,80 };
int Smallest  = int.MaxValue;
int secondsmallest = int.MaxValue;
for (int i = 0; i < arr1.Length; i++)
{
    if (arr1[i] < Smallest)
    {
        secondsmallest = Smallest ;
        Smallest = arr1[i] ;
    }
    else if (arr1[i] < secondsmallest && arr1[i] != Smallest )
    {
         secondsmallest= arr1[i];
    }
    
}
Console.WriteLine("Smallest = " + Smallest + " Secondsmallest = " + secondsmallest);
*/
//---------------------------------------------------------------------
/*
int[] arr = { 20,  50, 40, 5, 3 };
bool isUnique = true  ;
for (int i = 0;i < arr.Length; i++)
{
    for ( int j = 1 + i ; j < arr.Length; j++ )
    {
        if ( arr[i] == arr[j] )
        { 
            isUnique = false ;
            break;
        }
      
    }
    if ( !isUnique )
           break;
}
Console.WriteLine(isUnique ? " All Element are Unique " : " Duplicates Found ");
*/
//---------------------------------------------------------------------
/*
int[] arr1 = { 1, 2, 4, 5 };
int[] arr2 = { 2, 7, 8, 9 };
for (int i = 0; i < arr1.Length; i++)
{ 
    bool found = false ;
    for (int j = 0; j < arr2.Length; j++)
    {
        if (arr1[i] == arr2[j])
            found = true ;
        break;
    }
    bool areadyprined = false ;
    for (int K = 0; K < i; K++) {
        if (arr1[K] == arr2[K])
        {
            areadyprined = true;
            break;
        }
    }
    if ( (found == true) && (areadyprined ==false ))
    {
        Console.WriteLine( "Commen Element : " + arr1[i]);
    }
}
*/
//-------------------------------------------------------------------------
/*
int[] arr1 = { 1, 2, 4, 5 };
int[] arr2 = {1,2,4,5 };
bool areequal = true;
if ( areequal)
{
    for (int i = 0; i < arr1.Length; i++)
    {
        if (arr1[i] != arr2[i])
        {
            areequal = false; 
            break;
        }
    }

    Console.WriteLine(areequal);


}
*/
//-------------------------------------------
//             0   1   2   3    4
/*

int[] arr1 = { 10, 20, 50, 40, 60 };
int pos = 2;
int Value = 90;
int[] Result = new int[arr1.Length + 1];
for (int i = 0; i < pos; i++)
{
    Result[i] = arr1[i];
    Result[pos] = Value;

}
for (int i = pos; i > arr1.Length; i++)
    {
        Result[i +1 ] = arr1[i];
}
*/
//---------------------------------------------
/*
int[] arr = { 10, 20, 30, 40 };
int pos = 2;
int value = 99;

int[] result = new int[arr.Length + 1];

for (int i = 0; i < pos; i++)
    result[i] = arr[i];

result[pos] = value;

for (int i = pos; i < arr.Length; i++)
    result[i + 1] = arr[i];

Console.WriteLine(string.Join(" ", result));


*/
//-------------------------------------------------
/*
int[] arr = { 10, 20, 40, 50, 60, 70 };
int pos = 0;
int[] result = new int [ arr.Length - 1 ];
for (int i = 0; i < result.Length; i++)
{
    
    result[i] = i < pos ? arr[i] : arr[i + 1];
}
   
foreach (int i in result)
{
    Console.WriteLine(i);
}
*/
//------------------------------------------
/*
int[] salma = {1,-2,3,2,3};
for (int i = 0; i < salma.Length; i++)
{
    if(salma[i] < 0)
    {
        salma[i] = 0;
    }
}
foreach (int i in salma)
{
    Console.WriteLine(i);
}
*/
//-------------------------------------------
/*
int[] arr = { 20, 60, 40, 50 };
int temp = arr[0];
arr[0] = arr[arr.Length - 1];
arr[arr.Length-1] = temp;
foreach (int i in arr)
{
    Console.WriteLine(i);
}
*/
//---------------------------------------
//    بتحرك القيمة قدام  
/*
int[] arr = { 1, 2, 3, 4, 5, 6 };
int last = arr[arr.Length - 1];
for (int i = arr.Length - 1; i > 0; i--)
    arr[i] = arr[i - 1];
arr[0] = last;
foreach(int i in arr)
{
    Console.WriteLine(i);
}
*/
//------------------------------------------
/*
int[] arr = { 1, 2, 2, 4, 5, 6 };
//int[] result = new int[arr.Length];
List<int> result = new List<int>();
foreach (int n in arr)
{
    if (!result.Contains(n))
        result.Add(n);
}\
*/
//-------------------------------------------
/*
using System.Runtime.CompilerServices;

int[] arr1 = { 1, 2, 3 };
int[] arr2 = { 4, 5, 6 };
int[] result  = new int[arr1.Length + arr2.Length];
for (int i = 0; i < arr1.Length; i++)
{
    result[i] = arr1[i];
}
for (int i = 0; i < arr2.Length; i++)
{
    result[arr1.Length +i ] = arr2[i];
}
Console.WriteLine("Result Array : ");
for (int i =0;i<result.Length; i++)
{
    Console.WriteLine(result[i]+" ");
}
*/
//------------------------------------------------
//             Febonicce                 <-------------
/*
Console.WriteLine(" Enter N : ");
int n = int .Parse(Console.ReadLine());
int a = 0;
int b = 1;
for (int i = 0; i < n; i++)
{
    Console.WriteLine(a + "");
    int next = a + b;
    a = b;
    b = next;
}
*/
//------------------------------------------------
//               perfect Num 
/*
Console.WriteLine(" Enter N : ");
int N = int .Parse(Console.ReadLine());
int sum = 0;
for (int i = 1; i < N; i++)
{
    if (N  %  i == 0)
    {
        Console.WriteLine( i + " ");
        sum += i;
    }
}
Console.WriteLine(" Sum : " + sum);
if( N > 0 && sum == N)
{
    Console.WriteLine( " N : " + N + "IS PERFECT NUM ");
}
else
{
    Console.WriteLine(" N : " + N + "IS NOT PERFECT NUM ");
}
*/
//----------------------------------------------------------
/*Console.WriteLine(" Enter N : ");
int N = int .Parse(Console.ReadLine());
int[] arr = new int[N];
for (int i = N - 1; i >= 0; i--)
{
    Console.WriteLine(" arr : ");
    arr[i] = int .Parse(Console.ReadLine());
   
}
*/
/*
int[] arr = { 1, 3, 4, 2, 1 };
for (int i = 0; i < arr.Length; i++)
{
    bool Left = ( i==0 || arr[i] >  arr[i-1]);
    bool right = (i == i-1 || arr[i] > arr[i + 1]);
    if (Left && right)
    {
        Console.WriteLine("peak index " + i);
        break;
    }
}
*/
//--------------------------------
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
/*
Console.WriteLine(" Enter N : ");
int n = int .Parse(Console.ReadLine());
int[] arr = new int[n];
int max = int.MinValue;
int mai = int.MaxValue;
for (int i = n - 1; i >= 0; i++)
{
    Console.WriteLine(" arr : ");
    arr[i] = int.Parse(Console.ReadLine());
}
    for (int i = 1;i < n; i++)
{
    if (arr[i] > max)
    {
        max = arr[i];
    }
    if (arr[i] < mai)
    {
        mai = arr[i];
    }
    Console.WriteLine(" The Defrance = " + (max - mai));
}
*/
/*
Console.WriteLine(" Enter N : ");
int N = int.Parse(Console.ReadLine());
int[] arr = new int[N];
for (int i = N - 1; i >= 0; i--)
{
    Console.WriteLine(" arr : ");
    arr[i] = int.Parse(Console.ReadLine());

}
for (int i = 0; i < N; i++)
{
    if (arr[i] % 2 == 0)
    {
        Console.WriteLine(" 0 ");
    }
    else 
    {
        Console.WriteLine(" 1 ");
    }
}
*/
/*
Console.WriteLine(" Enter N: ");
int n = int.Parse(Console.ReadLine());
int[] arr = new int[n];
int K = 0;
for (int i = 0; i < n; i++) {
    arr[i] = int.Parse(Console.ReadLine());
}
    for (int i = 0; i < n; i++)
    {
        if (arr[i] != 0)
        {
            arr[K++] = arr[i];
        }
        while (K < n)
        {
            arr[K++] = 0;
        }
    }

      for 
    (int i = 0; i < n; i++) Console.Write(arr[i] + " ");
*/
/*
int[] arr = { 1, 2, 2, 3, 3 };
int result = 0;
for( int i = 0; i< arr.Length; i++)
{
    result ^= arr[i];
     
} 
Console.WriteLine(result);
*/
/*
int target = int.Parse(Console.ReadLine());
int[] arr = { 1, 2, 4, 5, 3 };
for (int i = 0; i < arr.Length; i++)
{
    for (int j = i+ 1; j < arr.Length; j++)
    {
        if(arr[i] + arr[j]== target)
            Console.WriteLine(arr[i] + " , " + arr[j]);
    }
}
*/
/*
int x = 4;
int i = 1;
do
{
    i++;
    if (x % i == 4)
        continue;
    x += i;
} while (i <= 10);
Console.WriteLine(x);
*/
/*
int[] arr = { 1, 5, 2, 4, 7 };
for (int i = 0; i < arr.Length - 1; i++)
{
    for (int j = 0; j < arr.Length - 1 - i; j++) {
        if (arr[j+1] > arr[j] )
        {
            int temp = arr[j];
            arr[j] = arr[arr.Length - 1 - j];
            arr[arr.Length - 1 - j] = temp;
        }
}
}

for(int i = 0; i < arr.Length; i++)
{
    Console.WriteLine(arr[i]+"");
}
*/
/*
int[] arr = { 1, 2, 5, 4, 6, 6 };
int K = 0;
for (int i = 0; i < arr.Length; i++)
{
    bool found = false;
    for (int j = 0; j < K; j++) {

        if ( K == arr[i])
        {
            found = true;
        } 
        
}
    for (int j = 0; j < arr.Length; j++)
    {
        Console.WriteLine( arr[i] );

    }
}
*/