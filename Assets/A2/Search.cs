using System;

namespace ADS.A2
{
    public static class Search
    {
        public static int BinarySearch<T>(this T[] sorted, T target) where T : IComparable<T>
        {
            if (sorted == null || sorted.Length == 0)
            {
                return -1; // Nothing to search in a null or empty array, returns -1 cuz we are looking for an index, and index -1 doesn't exist
            }

            int low = 0;
            int high = sorted.Length - 1;

            //is going to move middle until finds the target or until low is less or equal than high (which means there are no more items left to check)
            while (low <= high)
            {
                int mid = (low + high) / 2;                         //find the middle
                int comparison = sorted[mid].CompareTo(target);      //compare the value in the middle to the target

                if (comparison == 0)        //that's the value 
                {
                    return mid;
                }


                if (comparison < 0)
                {
                    low = mid + 1;      //low becomes the index next to the middle
                }
                else
                {
                    high = mid - 1;     //high becomes the index previous to the middle
                }
            }
            return -1;                  //couldn't find the target
        }
    }
}

