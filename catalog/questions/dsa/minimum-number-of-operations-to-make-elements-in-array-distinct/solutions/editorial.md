## Recount after each step

Simulate the process. Before each step, check whether the rest of the array has a repeat. If it does, remove the first three elements and check again. When the rest is distinct, the number of steps so far is the answer.

Each check reads the remaining array, and there are up to about a third as many steps as elements. That is O(n²) time and O(n) space. With at most 100 elements this is fast enough, so it is a correct answer.

## Scan from the right

Only the longest repeat-free tail matters. Read the array from the right, adding each value to a set. The first time a value is already in the set, a repeat sits to the left of it, so the scan stops.

The last position added is the first index that must survive. Say that index is `start`. The elements before it must be removed, and each step removes three, so the answer is `start` divided by three, rounded up.

Walk-through with `nums = [9, 8, 7, 6, 5, 5]`:

| Index | Value | Already seen? | Action |
|---|---|---|---|
| 5 | 5 | no | add, start = 5 |
| 4 | 5 | yes | stop |

The first kept index is 5, so five elements must go. Two steps remove six elements, and the rest is empty, so the answer is 2.

Each index is visited once: O(n) time. The set holds at most 100 distinct values, so the space is small.
