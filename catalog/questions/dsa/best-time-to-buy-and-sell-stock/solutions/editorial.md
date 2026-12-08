## Check every pair of days

A trade is a pair of days, buy first and sell later. Try every buy day and every later sell day, and keep the largest difference, starting from 0 so that not trading is the fallback. O(n²) time, O(1) space.

## Cheapest earlier price for every day

Fix the sell day instead. The best buy for it is the cheapest day before it, so build an array of the lowest price up to each day, then compare each day's price against the entry for the day before. O(n) time, O(n) space.

## One pass, keeping the lowest price so far

The array is only ever read one step back, so keep a single number instead: the lowest price seen so far. On each day, selling today against that lowest price is the best trade ending today; compare it with the best so far, then lower the lowest price if today is cheaper.

On the first example, `prices = [9, 4, 6, 2, 8, 5]`:

| Day | Price | Lowest so far | Sell today | Best |
|---|---|---|---|---|
| 0 | 9 | 9 | 0 | 0 |
| 1 | 4 | 4 | 0 | 0 |
| 2 | 6 | 4 | 2 | 2 |
| 3 | 2 | 2 | 0 | 2 |
| 4 | 8 | 2 | 6 | 6 |
| 5 | 5 | 2 | 3 | 6 |

O(n) time, O(1) space.

## Largest run of daily changes

Buying on one day and selling on a later day earns exactly the sum of the daily changes in between. So the answer is the largest sum of consecutive changes, or 0: scan the changes keeping the best run ending here and the best run overall. The same O(n) time and O(1) space, seen from another angle.
