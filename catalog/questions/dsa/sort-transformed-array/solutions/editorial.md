## Transform, then sort

Apply the function to every value and sort the results with the library sort. This is correct and short, and with at most 200 values it is instantly fast. It is O(n log n) time and O(n) space. The input was already sorted, though, so the sort is doing work the input has already done.

## Fill the result from the ends

The curve turns at one point. Outside that turn, its results only rise, or only fall, as you move away from it. So the largest result not yet placed is always at one of the two ends of `nums`, and the same holds for the smallest.

Which end, and where the value goes, depends on the sign of `a`:

- If `a` is zero or positive, the curve opens upward or is a straight line rising to the right. The largest results sit at the two ends. Compare the two end results, put the larger one at the back of the output, and move that end inward. Fill from the back.
- If `a` is negative, the curve opens downward. The smallest results sit at the two ends. Put the smaller end result at the front of the output, and move that end inward. Fill from the front.

Take example-1, `nums` = [-3, -1, 0, 2, 5] with `a` = 2, `b` = -1, `c` = 4. The transformed values are 25, 7, 4, 10 and 49. Here `a` is positive, so fill from the back. The ends give 25 and 49, and 49 goes last. Then 25 against 10 gives 25, then 10 against 7 gives 10, then 7 against 4 gives 7, and the last value, 4, goes first. The output is 4, 7, 10, 25, 49.

Each step places one value and moves one pointer, so the walk is O(n) time. The output is the only extra space.
