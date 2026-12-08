using System;

class ArrayProgram
{
    static void Main()
    {
        int[] marks = new int[5];
        marks = new int[] { 10, 20, 30, 40, 50 };

        // to print all marks in the array
        Console.WriteLine("The marks are:");
        for (int i = 0; i < marks.Length; i++)
        {
            Console.WriteLine(marks[i]);
        }

        // to find the maximum mark in the array
        int maxMark = marks[0];
        for (int i = 1; i < marks.Length; i++)
        {
            if (marks[i] > maxMark)
            {
                maxMark = marks[i];
            }
        }

        Console.WriteLine("The maximum mark is: " + maxMark);

        // to find the minimum mark in the array
        int minMark = marks[0];
        for (int i = 1; i < marks.Length; i++)
        {
            if (marks[i] < minMark)
            {
                minMark = marks[i];
            }
        }

        Console.WriteLine("The minimum mark is: " + minMark);

        // find average of marks in the array
        int sum = 0;
        for (int i = 0; i < marks.Length; i++)
        {
            sum += marks[i];
        }
        Console.WriteLine("The sum of marks is: " + sum);
        Console.WriteLine("The average mark is: " + (double)sum / marks.Length);

        // find the second maximum mark in the array
        int max = marks[0];
        int secondMax = marks[1];
        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] > max)
            {
                secondMax = max;
                max = marks[i];
            }
            else if (marks[i] > secondMax && marks[i] != max)
            {
                secondMax = marks[i];
            }
        }
        Console.WriteLine("The second maximum mark is: " + secondMax);

        // odd no of marks in the array
        int oddCount = 0;
        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] % 2 != 0)
            {
                Console.WriteLine(marks[i]);
                oddCount++;
            }
        }
        Console.WriteLine("The number of odd marks is: " + oddCount);

        // even no of marks in the array
        int evenCount = 0;
        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] % 2 == 0)
            {
                Console.WriteLine(marks[i]);
                evenCount++;
            }
        }
        Console.WriteLine("The number of even marks is: " + evenCount);


        // reverse the array
        Console.WriteLine("The marks in reverse order are:");

      
        for (int i = marks.Length - 1; i >= 0; i--)
        {
            Console.Write(marks[i] + " ");
        }

    // merge two arrays
        int[] marks2 = new int[] { 60, 70, 80, 90, 100 };
        int[] mergedArray = new int[marks.Length + marks2.Length];
        for (int i = 0; i < marks.Length; i++)
        {
            mergedArray[i] = marks[i];
        }
        for (int i = 0; i < marks2.Length; i++)
        {
            mergedArray[marks.Length + i] = marks2[i];
        }
        Console.WriteLine("The merged array is:");
        for (int i = 0; i < mergedArray.Length; i++)
        {
            Console.Write(mergedArray[i] + " ");
        }
      // rotate the array
        int[] rotatedArray = new int[marks.Length];
        for (int i = 0; i < marks.Length; i++)
        {
            rotatedArray[i] = marks[(i + 2) % marks.Length];
        }
        Console.WriteLine("The rotated array is:");
        for (int i = 0; i < rotatedArray.Length; i++)
        {
            Console.Write(rotatedArray[i] + " ");
        }

    }


}
