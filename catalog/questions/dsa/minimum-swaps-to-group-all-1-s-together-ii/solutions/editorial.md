## Count every run

The ones must end up in one run of length `k`, where `k` is how many ones the array holds. So the answer is `k` minus the most ones that any run of length `k` already holds. A run can start at any position and wrap past the last index back to the first.

Try every starting position. For each one, count the ones in the `k` positions that begin there, and keep the largest count. Each start costs `k` steps, so the whole check takes O(n·k) time and O(1) extra space. That is correct, but it is far too slow when the array is long and holds many ones.

## Slide one window round the circle

Two neighbouring starts share `k - 1` positions. Moving from one start to the next drops one position on the left and takes in one on the right, so the count changes by at most one each way. Update it in place rather than recounting.

Begin with the run at start 0, then move it forward one position at a time, wrapping the index past the end. Keep the largest count. This takes O(n) time and O(1) extra space.

Walk through `[1, 0, 1, 0, 0, 0]`. It holds `k = 2` ones. These are the counts for the six starts:

| Start | Positions | Ones held |
|---|---|---|
| 0 | 0, 1 | 1 |
| 1 | 1, 2 | 1 |
| 2 | 2, 3 | 1 |
| 3 | 3, 4 | 0 |
| 4 | 4, 5 | 0 |
| 5 | 5, 0 | 1 |

The best count is 1, so the answer is 2 − 1 = 1. One swap, moving the one at index 2 to index 1, gives `[1, 1, 0, 0, 0, 0]`.
