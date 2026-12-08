## Test every cut

Look at each position where the list could be cut, after that position. A cut is safe when the largest value on the left is no bigger than the smallest value on the right. When every piece is sorted and the cut is safe, the joined result is sorted.

For each cut, take the largest on the left and the smallest on the right. Count the safe cuts, and add the last position, which is always safe. The total is the number of pieces. Each check costs O(n), so the whole thing is O(n²) time. It is fast enough at this limit of 2000 values, but a single pass is better.

## Largest so far against the smallest after

Build a helper list once: for each position, the smallest value at or after it, computed from the right. Then scan left to right, keeping the largest value so far. A position is a safe cut when that largest value is no more than the helper value just after it. Count those positions, the last one included.

Each value is read a constant number of times: O(n) time and O(n) space for the helper list.

Walk through `arr = [2, 1, 4, 3, 6, 5]`. The helper list of the smallest value at or after each position is `[1, 1, 3, 3, 5, 5]`, with the position past the end treated as infinity:

| Position | Value | Largest so far | Smallest after | Safe cut? |
|---|---|---|---|---|
| 0 | 2 | 2 | 1 | no |
| 1 | 1 | 2 | 3 | yes |
| 2 | 4 | 4 | 3 | no |
| 3 | 3 | 4 | 5 | yes |
| 4 | 6 | 6 | 5 | no |
| 5 | 5 | 6 | infinity | yes |

Three safe cuts: the pieces are `[2, 1]`, `[4, 3]` and `[6, 5]`, so the answer is 3.
