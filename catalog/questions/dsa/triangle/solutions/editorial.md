## Try every walk

A triangle with n rows has 2^(n-1) walks from top to bottom, since each step has two choices. Add up each walk and keep the smallest total. This is correct, but with 200 rows there are far too many walks to try. O(2^n) time, O(n) space for the recursion.

## Fill a copy with the best totals

Copy the triangle. Going up from the second-last row, add each number to the smaller of the two totals under it. Each cell of the copy then holds the cheapest total from that number down to the bottom, and the top cell is the answer. Every number is handled once: O(n^2) time, but the copy costs O(n^2) space.

## Keep one row of totals

The copy only matters one row at a time. Start with the bottom row in a single list. For each row above, going left to right, replace position j with its own value plus the smaller of positions j and j+1. Position j+1 still holds the row below's total when j is reached, so nothing is read too early. After the top row is done, the list holds one number: the answer. O(n^2) time, O(n) space.

On the first example, `[[4], [9, 2], [5, 8, 3], [7, 1, 6, 2]]`, the list starts as `[7, 1, 6, 2]`:

| Row | Update | List after |
|---|---|---|
| 2 | 5 + min(7, 1), 8 + min(1, 6), 3 + min(6, 2) | 6, 9, 5 |
| 1 | 9 + min(6, 9), 2 + min(9, 5) | 15, 7 |
| 0 | 4 + min(15, 7) | 11 |

The answer is 11, the walk 4, 2, 3, 2.
