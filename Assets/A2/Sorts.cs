using System;

namespace ADS.A2
{
    public static class Sorts
    {
        public static void Swap<T>(T[] items, int i, int j)
        {
            T temp = items[i];
            items[i] = items[j];
            items[j] = temp;
        }

        public static void BubbleSort<T>(this T[] items) where T : IComparable<T>
        {
            for (int end = items.Length - 1; end > 0; end--)
            {
                bool swapped = false;
                for (int i = 0; i < end; i++)
                {
                    if (items[i].CompareTo(items[i + 1]) > 0)
                    {
                        Swap(items, i, i + 1);
                        swapped = true;
                    }
                }

                if (!swapped)
                {
                    return;
                }
            }
        }

        public static void InsertionSort<T>(this T[] items) where T : IComparable<T>
        {
            if (items == null || items.Length <= 1)         //we check the array has items, or it has just one element is already sorted
            {
                return;
            }

            for (int i = 1; i <= items.Length - 1; i++)     // Start at index 1 cuz we assumed index 0 is already sorted
            {
                T current = items[i];
                int j = i - 1;

                while (j >= 0 && items[j].CompareTo(current) > 0)       //shift the bigger element right
                {
                    items[j + 1] = items[j];
                    j--;
                }

                items[j + 1] = current;     //place current in it position
            }
        }

        public static void MergeSort<T>(this T[] items) where T : IComparable<T>
        {
            if (items == null || items.Length <= 1)         //we check the array has items, or it has just one element is already sorted
            {
                return;
            }

            int middle = items.Length / 2;              //finds the middle of the array
            T[]  left = new T[middle];                  //saves the first half in a new array named left
            
            for (int i = 0; i < middle; i++)            //is going to fill left with the first half of the original array
            {
                left[i] = items[i];
            }

            T[] right= new T[items.Length - middle];    //saves the second half in a new array named right

            for (int i = middle; i < items.Length; i++) //is going to fill rightt with the second half of the original array
            {
                right[i - middle] = items[i];
            }


            //recursion, we are calling the same function inside the function until the if in the begining is true
            left.MergeSort();
            right.MergeSort();

            Merge(items, left, right);
        }

        private static void Merge<T>(T[] target, T[] left, T[] right) where T : IComparable<T>
        {
            int i = 0;      //points to the current element in left
            int j = 0;      //points to the current element in right
            int k = 0;      //points to the index where the sorted element is going to be stored in the sorted array

            while (i<left.Length && j<right.Length) // checks that left an right have items left
            {
                if (left[i].CompareTo(right[j]) <= 0)  //we compare left item with right item and if it is <=0 the item in the left goes to the sorted array
                {
                    target[k] = left[i];
                    i++;
                }
                else                                   //if it is not <=0 then right goes to the sorted array in the index wehere k is pointing
                {
                    target[k] = right[j];
                    j++;
                }
                k++;                                   //we move k to the next index
            }

            // when we are left with just one array with elements
            while(i < left.Length)
            {
                target[k] = left[i];
                i++;
                k++;
            }

            while (j <right.Length)
            {
                target[k] = right[j];
                j++;
                k++;
            }

        }

        public static void QuickSort<T>(this T[] items) where T : IComparable<T>
        {
            if (items == null || items.Length <= 1)         //we check the array has items, or it has just one element is already sorted
            {
                return;
            }

            int low = 0;
            int high = items.Length - 1;

            QuickSortRecursive(items, low, high);
        }

        private static void QuickSortRecursive<T>(T[] items, int low, int high) where T : IComparable<T>
        {
            if (low >= high)                            //when low and high are the same index. This is the base case for the recursion
            {
                return;
            }

            int pivotIndex = Partition(items, low, high);     //we saved the index where the pivot is after doing the partition
            QuickSortRecursive(items, low, pivotIndex - 1);   //sorts the left side of the pivot
            QuickSortRecursive(items, pivotIndex + 1, high);  //sorts the right side of the pivot
        }

        private static int Partition<T>(T[] items, int low, int high) where T : IComparable<T>
        {
            T pivot = items[high];
            int i = low-1;

            for (int j = low; j < high; j++)
            {
                if (items[j].CompareTo(pivot) <= 0) //Compares the item that is in j with the item in pivot
                {
                    i++;                        //move i to the right one space
                    T valueAtI = items[i];      //save the item that was in that index to not lose it 
                    items[i] = items[j];        //save the item in j in the index where i is
                    items[j] = valueAtI;        //save the item that was in valueati in the index j
                }
            }
            T valueInPivot = items[i + 1];
            items[i + 1] = items[high];         //move the pivot to i+1
            items[high] = valueInPivot;         //we put the value that was in the valueinpivot in high

            return i + 1;                       //return the index where the current pivot is
        }
    }
}
