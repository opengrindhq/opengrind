## Pick the best next piece

Think of each number as a piece of text. At each step, look at the pieces still left and take the one that gives the bigger join when it goes next. Take the join test on two pieces `a` and `b`: write `a` then `b`, and compare it with `b` then `a`. Keep picking until none are left. Each pick scans the whole list, so this is O(n² · d) time, where `d` is the longest digit count (at most 10 here), and O(n · d) space.

## Sort by the pairwise join

The same join test works as a sort. Put `a` before `b` when `a + b` is bigger than `b + a`. That order is consistent, so sorting with it lands on the same answer as picking one piece at a time, but with far fewer comparisons: O(n log n · d) time, O(n · d) space.

When the sorted pieces are joined, a leading zero means every number was zero, so return `"0"`.

Walk through the first example, `nums = [1, 20, 3]`:

| Pair | Join one way | Join the other way | Goes first |
|---|---|---|---|
| 3 and 20 | 320 | 203 | 3 |
| 20 and 1 | 201 | 120 | 20 |
| 3 and 1 | 31 | 13 | 3 |

The sorted order is 3, 20, 1, which joins to `"3201"`.
