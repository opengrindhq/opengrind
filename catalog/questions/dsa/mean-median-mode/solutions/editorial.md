## Count each value

Find the mean from the sum over N and reduce it. Sort a copy of the list to read the median. For the mode, count every distinct value by scanning the whole list. That is correct, but each value costs a full pass over the list, so the total is `O(n^2)` time, with `O(n)` space for the sorted copy.

## Sort and scan

Sort a copy of the list once. The median is the middle value, or the sum of the two middle values over 2 when N is even. Both fractions are then reduced by their greatest common divisor, the largest number that divides both parts. The mode comes from one pass over the sorted copy: equal values sit side by side, so each run gives a count. Keep the longest run seen, and replace it only on a strictly longer run. The runs come in increasing order, so the first run to reach the top count holds the smallest tied value.

Walkthrough on the first example, nums = [4, 8, 15, 16, 23, 42]. The sum is 108 over 6, and the greatest common divisor of 108 and 6 is 6, so the mean is 18/1. The middle two values are 15 and 16, so the median is 31/2. Every run has length 1, so the first run, 4, is kept as the mode.

Time is `O(n log n)` for the sort and the scan is linear. Space is `O(n)` for the sorted copy.
