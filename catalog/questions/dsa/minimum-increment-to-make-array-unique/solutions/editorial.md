## Try every way to spread the values

A value can be raised to any number at or above its own. Trying every combination of final values, and keeping the cheapest one that is all distinct, is correct. But the choices multiply quickly, so it is only practical for a handful of values.

## Sort, then give each value the lowest free spot

Sort the values. Then walk through them from the smallest. Each value takes the lowest spot that is at least its own value and above the spot the previous value took. Its cost is the distance it moved.

This is the cheapest choice. Once the values are in order, a value that takes a lower spot leaves more room above it for the values after it, so it never makes a later value's job harder. Any other assignment can be shown to cost at least as much.

Walk through `nums = [4, 4, 2, 2]`. Sorted, the values are 2, 2, 4, 4:

| Value | Lowest spot | Moves |
|---|---|---|
| 2 | 2 | 0 |
| 2 | 3 (above the previous spot 2) | 1 |
| 4 | 4 | 0 |
| 4 | 5 (above the previous spot 4) | 1 |

The total is 2 moves. The final list is 2, 3, 4, 5.

Sorting takes O(n log n) time, and the walk after it takes O(n). The sorted copy needs O(n) space.
