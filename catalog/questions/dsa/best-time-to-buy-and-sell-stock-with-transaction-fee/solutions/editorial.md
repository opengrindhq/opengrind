## Table of the two states for every day

On each day you are either holding a share or not. Keep a table with the best cash you can have with no share, and the best value you can have with one share. Each day's entries come from the day before.

With no share, you either had none yesterday, or you sold today and paid the fee. With a share, you either had one yesterday, or you bought today using yesterday's cash. The answer is the no-share value on the last day.

This is correct, because every trade plan is one path through these two states. It costs O(n) time and O(n) space for the two tables.

## Two running totals

The tables only ever look one day back, so two numbers are enough. Keep the current best cash and the current best value with a share. Each new day, compute both new values from the old ones, then replace the two numbers. Pay the fee in the sale step, once per sale.

On the example `prices = [4, 8, 3, 9]` with `fee = 2`, the two totals move like this:

| Day | Price | Cash (no share) | Holding (one share) |
|---|---|---|---|
| start | 4 | 0 | −4 |
| 1 | 8 | max(0, −4 + 8 − 2) = 2 | max(−4, 0 − 8) = −4 |
| 2 | 3 | max(2, −4 + 3 − 2) = 2 | max(−4, 2 − 3) = −1 |
| 3 | 9 | max(2, −1 + 9 − 2) = 6 | max(−1, 2 − 9) = −1 |

The last cash value is 6. That is buying at 4 and selling at 8 for 2, then buying at 3 and selling at 9 for 4.

This takes O(n) time, since each day does a fixed amount of work, and O(1) extra space.
