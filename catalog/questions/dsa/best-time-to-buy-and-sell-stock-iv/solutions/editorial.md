## Try every plan of trades

A plan is a list of trades that do not overlap. Each trade buys on one day and sells on a later day, and the plan uses at most `k` of them. We can try every plan and keep the largest total. That is correct, but the number of plans grows far too fast. With 1,000 days and a limit of 100 trades, no computer can finish. The time grows like n to the power 2k.

## Track the best cash for each number of trades

Walk the days once. Keep two rows, one entry for each trade count `j` from 1 to `k`:

- `sell[j]`: the best profit after at most `j` trades, with no stock in hand.
- `buy[j]`: the best cash after at most `j` buys, while holding one share.

On a day with price `p`, the new `buy[j]` is the better of the old value and buying today with the profit from `j - 1` trades (`sell[j-1] - p`). The new `sell[j]` is the better of the old value and selling today (`buy[j] + p`). Use yesterday's sell values for the buy step, so one day never both sells and buys.

Take `k = 2` and `prices = [6, 1, 3, 2, 4, 7]`. The table shows the best profit after each day:

| Day | Price | At most 1 trade | At most 2 trades |
|---|---|---|---|
| 1 | 6 | 0 | 0 |
| 2 | 1 | 0 | 0 |
| 3 | 3 | 2 | 2 |
| 4 | 2 | 2 | 2 |
| 5 | 4 | 3 | 4 |
| 6 | 7 | 6 | 7 |

The last entry in the second column is 7. It comes from buying at 1 and selling at 3, then buying at 2 and selling at 7.

This takes O(n × k) time and O(k) space. For 1,000 days and 100 trades, that is 100,000 steps.
