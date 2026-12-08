## Check every group of four

Use four nested loops. The first loop picks a position, the second a later one, and so on, so each group of four positions is checked once. Sort each group that matches and store it in a set, so equal groups found at other positions appear once.

This is correct. At the largest size it does about 65 million checks, far more work than the answer needs.

## Sort, fix two values, and search the rest from both ends

Sort the list. Any group of four, in sorted order, has a smallest value `a`, then `b`, `c`, `d`. Fix `a` and `b` with two loops. The rest is the same problem as a two-sum on the values after `b`, and a sorted list lets two pointers solve it in one pass: start one at the first value after `b` and the other at the end.

If the four values add to too little, move the left pointer up, because that is the only way to get a larger sum. If they add to too much, move the right pointer down. When they match, record the group, then move both pointers inward and skip any repeated values, so the same group is not recorded again.

Take `nums = [-2, 5, -1, 7, 0, 3, -3, 4]` with target 6. After sorting: `[-3, -2, -1, 0, 3, 4, 5, 7]`. Fix `a = -3` and `b = -2`. The pointers start at `-1` and `7`:

| Left | Right | Sum | Move |
|---|---|---|---|
| -1 | 7 | 1 | left up |
| 0 | 7 | 2 | left up |
| 3 | 7 | 5 | left up |
| 4 | 7 | 6 | match: record [-3, -2, 4, 7] |

Each pair `(a, b)` costs a linear pass over the rest, and there are O(n^2) pairs. The time is O(n^3). Only the sorted copy and a few counters are kept beyond the output.
