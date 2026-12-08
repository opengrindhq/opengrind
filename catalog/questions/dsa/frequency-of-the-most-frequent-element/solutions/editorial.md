## Try every target and walk left

Pick a value as the target. Sort the values first, then walk left from the target, adding each smaller value to the run. The cost of a run is the number of steps it takes to raise every value in it up to the target. Each new value adds its gap to the target, so the cost is easy to keep as you go. Stop when the cost goes over k, and keep the longest run seen. The walk for one target can cover the whole array, so this is O(n²) time, O(1) space beyond the sort. It is too slow at the largest sizes.

## Slide a window over the sorted values

Sort the values. Keep a window from `left` to `right`. Its cost is the window size times the largest value, minus the sum of the values in it.

Move `right` forward and add the new value to the window. The cost can only go up. If it is now over k, move `left` forward until the cost is back within k. Each value joins the window once and leaves at most once, so the walk is linear after the sort: O(n log n) time, O(1) extra space.

Walk through the second example, `nums = [1, 1, 1, 4, 9]`, `k = 9`, already sorted:

| Right value | Window | Cost | Within 9? | Best |
|---|---|---|---|---|
| 1 | `[1]` | 0 | yes | 1 |
| 1 | `[1, 1]` | 0 | yes | 2 |
| 1 | `[1, 1, 1]` | 0 | yes | 3 |
| 4 | `[1, 1, 1, 4]` | 4 × 4 − 7 = 9 | yes | 4 |
| 9 | `[1, 1, 1, 4, 9]` | 9 × 5 − 16 = 29 | no, drop a 1 | 4 |
| 9 | `[1, 1, 4, 9]` | 9 × 4 − 15 = 21 | no, drop a 1 | 4 |
| 9 | `[1, 4, 9]` | 9 × 3 − 14 = 13 | no, drop a 1 | 4 |
| 9 | `[4, 9]` | 9 × 2 − 13 = 5 | yes | 4 |

The answer is 4.
