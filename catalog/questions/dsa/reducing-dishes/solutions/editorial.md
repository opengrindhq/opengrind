## Dynamic programming

For any chosen set of dishes, sorting them in ascending order of satisfaction maximizes the total score because larger ratings receive larger multipliers.

After sorting `satisfaction` in ascending order, let `dp[t]` be the maximum score achieved by picking exactly `t` dishes from the dishes considered so far. When considering a dish with rating `s`, picking it as the `t`-th dish yields `dp[t - 1] + t * s`. Updating `dp[t]` backwards from `n` down to 1 avoids reusing the same dish: O(n²) time and O(n) space.

## Greedy accumulation

Notice what happens when you introduce a new dish before an already-selected sequence of dishes: the new dish is served at time 1, and every previously selected dish shifts one unit later in time. Each previous dish has its multiplier increased by 1. Therefore, adding a dish with rating `s` increases the total score by `(sum of previously chosen dishes) + s`.

To take advantage of this, sort the dishes in descending order and greedily add dishes one by one from greatest to smallest. Maintain a running sum of the chosen ratings. As long as `running_sum + s > 0`, including this dish yields a net increase in the total score. The moment `running_sum + s <= 0`, any further dishes have even smaller ratings and will only decrease the score, so the process can terminate immediately.

Consider the first example, `satisfaction = [-3, -9, 0, 4, 2]`. Sorted descending, the ratings are `[4, 2, 0, -3, -9]`:

| Dish rating | Running sum | Total score | Decision |
|---|---|---|---|
| 4 | 4 | 4 | Keep |
| 2 | 4 + 2 = 6 | 4 + 6 = 10 | Keep |
| 0 | 6 + 0 = 6 | 10 + 6 = 16 | Keep |
| -3 | 6 + (-3) = 3 | 16 + 3 = 19 | Keep |
| -9 | 3 + (-9) = -6 | 19 | Stop (3 + (-9) <= 0) |

The chosen dishes are -3, 0, 2, 4, giving `1 * (-3) + 2 * 0 + 3 * 2 + 4 * 4 = 19`.

Sorting takes O(n log n) time and the linear accumulation pass takes O(n) time, using O(1) auxiliary space beyond the sort.
