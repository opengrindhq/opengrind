## Count the penalty for every closing hour

For each closing hour `j`, count the quiet hours before `j`, and the busy hours from `j` onward. Their sum is the penalty. Keep the lowest penalty, and the earliest hour that gives it. This is correct, and it is simple. But each count rescans part of the string, so for 100,000 hours the work is O(n²) time, with O(1) extra space.

## Move the closing time one hour at a time

Closing at hour 0 costs one for each customer, since every customer is turned away. Now move the closing time from `j` to `j + 1`. Only the hour just passed, hour `j`, changes its status:

- If hour `j` has a customer, the shop was closed to them and is now open. The penalty drops by one.
- If hour `j` has no customer, the shop is now open with nobody coming. The penalty rises by one.

So one pass over the hours gives every penalty. Keep the running penalty and the lowest one seen. Update the best only on a strict improvement, so the earliest hour wins a tie. This takes O(n) time and O(1) space.

On `NYYNN`, the penalty starts at 2, the number of customers:

| Closing hour `j` | Hour just passed | Penalty |
|---|---|---|
| 0 | (none) | 2 |
| 1 | `N`, quiet, so +1 | 3 |
| 2 | `Y`, busy, so -1 | 2 |
| 3 | `Y`, busy, so -1 | 1 |
| 4 | `N`, quiet, so +1 | 2 |
| 5 | `N`, quiet, so +1 | 3 |

The lowest penalty is 1, first reached at hour 3, so the answer is 3.
