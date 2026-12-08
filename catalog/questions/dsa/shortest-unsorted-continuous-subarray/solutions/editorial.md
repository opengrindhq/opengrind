## Try every run

Pick a run of positions, sort a copy of the list with only that run sorted, and check whether the whole list is now in order. Do this for every run, and keep the shortest one that works.

This is correct, since the answer is one of these runs. But there are about n²/2 runs, and each one costs a sort and a check over the whole list. The time is O(n³ log n).

## Sort a copy, then compare

Sort a copy of the list. Now compare the two lists from the left. The first position where they differ is where the run must start, because every position before it already holds the value it should. Compare from the right in the same way to find where the run must end. The run is the stretch between those two positions.

The time is dominated by the sort, O(n log n), and the copy takes O(n) space.

## Scan with a running maximum and a running minimum

Sorting is not needed. Take the third example, `[7, 9, 10, 8, 11, 12]`.

Scan from the left, keeping the biggest value seen so far. The values are 7, 9, 10, and then 8 is below the biggest so far, which is 10. So position 3 must be in the run. Nothing after it is below the biggest so far, so 3 is the right end.

Scan from the right, keeping the smallest value seen so far. The values are 12, 11, then 8 is the smallest so far. The value 10 at position 2 is above the smallest after it, which is 8, so position 2 is in the run. Going on, the value 9 at position 1 is also above 8, so position 1 is in the run. The value 7 at position 0 is not above anything after it, so it stays out. The left end is position 1.

The run runs from position 1 to position 3, which is three positions.

Each side is one scan, so the time is O(n), and only two running values are kept, so the space is O(1).
