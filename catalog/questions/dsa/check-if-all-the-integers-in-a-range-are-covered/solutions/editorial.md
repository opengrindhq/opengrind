## Mark the starts and ends, then sweep

Coverage only changes at the edges of intervals. So instead of asking, for each value, which intervals hold it, record the changes.

Make a row of marks, one per value from 1 to 51, because an interval ending at 50 takes one away at 51. For each interval `[start, end]`, add 1 at `start`, and take 1 away at `end + 1`, the value just after the interval. Then walk the values from 1 upward with a running total. The running total at a value is the number of intervals that cover it. A value from `left` to `right` with a total of zero is a gap, so the answer is false.

Walk through the first example, `ranges = [[3, 6], [1, 2]]`, `left = 1`, `right = 6`.

The interval `[3, 6]` adds 1 at value 3 and takes 1 away at value 7. The interval `[1, 2]` adds 1 at value 1 and takes 1 away at value 3. The marks are therefore +1 at 1, 0 at 3 and -1 at 7.

| Value | Mark | Running total |
|---|---|---|
| 1 | +1 | 1 |
| 2 | 0 | 1 |
| 3 | 0 | 1 |
| 4 | 0 | 1 |
| 5 | 0 | 1 |
| 6 | 0 | 1 |

Every value from 1 to 6 has a total of at least 1, so the answer is true.

A simpler method also works. For each value, check each interval. There are at most 50 values and 50 intervals, so that is at most 2,500 comparisons, and the limits make it fast enough. The sweep is the better habit, because it still works when the limits grow. Its cost is the number of intervals plus the largest value, which is O(n + m) time and O(m) space.
