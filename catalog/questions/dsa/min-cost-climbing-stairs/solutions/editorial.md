## Keep the cheapest total for every step

Let `best[i]` be the cheapest total of fees to arrive at step `i`, before paying for it. Arriving at step `i` means leaving step `i - 1` or step `i - 2`. So `best[i]` is the smaller of `best[i - 1] + cost[i - 1]` and `best[i - 2] + cost[i - 2]`. Steps 0 and 1 cost nothing to arrive at. The top is step `n`, and the answer is `best[n]`.

This is correct, with one value per step. It takes O(n) time and O(n) space.

## Keep only the last two totals

Each step depends only on the two steps below it, so the full list is more than we need. Keep two numbers: the cheapest totals for the two steps just passed. Move up one step at a time, and replace the older number with the newer one. This is O(n) time and O(1) space.

Take `cost = [3, 0, 2, 9]`, so the top is step 4:

| Step | Cheaper of the two routes into it | Cheapest total |
|---|---|---|
| 0 | start here, free | 0 |
| 1 | start here, free | 0 |
| 2 | from 0: 0 + 3 = 3, from 1: 0 + 0 = 0 | 0 |
| 3 | from 2: 0 + 2 = 2, from 1: 0 + 0 = 0 | 0 |
| 4 (top) | from 3: 0 + 9 = 9, from 2: 0 + 2 = 2 | 2 |

The answer is 2. The route starts on step 1, leaves it for free, and pays 2 to leave step 2.
