## Track three states

Scan the list once. For the next element, the only thing that matters from the past is how many taken elements came just before it: none, one or two. Three numbers hold the best sum for each case.

- `skip`: the best sum so far where the current element is skipped.
- `one`: the best sum where the current element is taken and the element before it was skipped.
- `two`: the best sum where the current element is taken and the element before it was taken too.

For a new element `x`, skipping it is allowed from any of the three states, so the new `skip` is the largest of the old three. Taking it is allowed after a skip, which gives the new `one` as the old `skip` plus `x`. Taking it after a single take gives the new `two` as the old `one` plus `x`. Taking it after two takes would make three in a row, so that case is not allowed.

Walk through `nums = [4, 1, 1, 9, 2]`. Unreachable states are shown as none.

| After element | skip | one | two |
|---|---|---|---|
| start | 0 | none | none |
| 4 | 0 | 4 | none |
| 1 | 4 | 1 | 5 |
| 1 | 5 | 5 | 2 |
| 9 | 5 | 14 | 14 |
| 2 | 14 | 7 | 16 |

The answer is the largest of the last row, 16: drop the middle 1 at position 2.

Each element is one step, so the time is O(n). Only three numbers are kept, so the space is O(1).