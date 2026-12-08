## Extend from every pair of starts

Take each position `i` in `nums1` and each position `j` in `nums2`. From those two positions, step forward while the values match and count the steps. The largest count over all pairs is the answer.

This is correct and simple. A run can start at any pair, so every pair is checked. The work is O(n · m · min(n, m)) in the worst case, because a long match can be extended from many starts. With 1,000 values in each array and all values equal, that is hundreds of millions of steps.

## Table of run lengths, one row at a time

Let `run[i][j]` be the length of the matching run that ends at `nums1[i]` and `nums2[j]`. If the two values differ, no run ends there, so `run[i][j] = 0`. If they match, the run is one longer than the run that ends one step back in both arrays: `run[i][j] = run[i-1][j-1] + 1`.

Each cell needs only one earlier cell, so each row needs only the row before it. Keep the largest value seen. That is the answer.

On the first example, `nums1 = [2, 6, 8, 3]` and `nums2 = [6, 8, 3, 5, 1]`, the table has one row for each value in `nums1` and one column for each value in `nums2`. Only the matching cells are non-zero:

| nums1 value | 6 | 8 | 3 | 5 | 1 |
|---|---|---|---|---|---|
| 2 | 0 | 0 | 0 | 0 | 0 |
| 6 | 1 | 0 | 0 | 0 | 0 |
| 8 | 0 | 2 | 0 | 0 | 0 |
| 3 | 0 | 0 | 3 | 0 | 0 |

Each match is one more than the diagonal cell before it: the 8 in the third row is 1 + 1 = 2, and the 3 in the last row is 2 + 1 = 3. The largest cell is 3.

The table has n · m cells, each done in constant time: O(n · m) time. Only one row is kept, so the space is O(m).
