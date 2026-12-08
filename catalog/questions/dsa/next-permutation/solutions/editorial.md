## Try every arrangement

Write out every arrangement of the values. Keep the smallest one that is larger than the current list. If none is larger, the answer is the smallest arrangement, which is the sorted list. This is correct, and it is easy to check by hand. But the number of arrangements grows as n factorial. At 10 values there are over three million, and at 100 values the search never ends. It is too slow beyond a handful of values.

## Sort the tail

Find the place to change: scan from the right for the first value that is smaller than the value after it. Swap that value with the smallest larger value to its right. Then sort everything after that place. Sorting gives the smallest order for the tail, so the result is right. It costs O(n log n), and at 100 values that is well within the limits.

## Swap once, reverse the tail

The values to the right of the place are already in decreasing order, because the scan stopped at the first place that is smaller than what follows. After the swap they are still in decreasing order. Reversing them turns them into increasing order, which is their smallest arrangement. No sort is needed.

Take the list 2, 6, 5, 4, 1. From the right, 2 is smaller than 6, so the place is the first value. The smallest value larger than 2 to its right is 4. Swap them to get 4, 6, 5, 2, 1. The tail is 6, 5, 2, 1, which is decreasing. Reverse it to get 1, 2, 5, 6. The answer is 4, 1, 2, 5, 6.

If the scan finds no such place, the whole list is decreasing, which is the largest arrangement. Reversing the whole list gives the smallest one.

The time is O(n): one scan to find the place, one scan to find the smallest larger value, and one reversal. The extra space is O(1).
