## Try every split

Pick a day to split the row in two. The first trade must finish on or before the split, and the second must start on or after it, so the two trades are independent. For each split, find the best single trade on the left side and the best on the right side, and add them. Keep the largest total.

Finding the best single trade on one side means keeping the lowest price seen so far and asking what selling today would earn. That takes one pass per side.

Trying all `n` splits and scanning each side every time costs O(n²) time and O(1) extra space. With 100,000 days that is far too slow.

## Track four values

Walk the days once and keep four running values:

- `buy1`: the best cash after buying once.
- `sell1`: the best cash after selling once.
- `buy2`: the best cash after buying a second time.
- `sell2`: the best cash after selling twice.

On each day, update them in that order. Each stage is fed by the one before it: a sell adds today's price to the matching buy, and a buy takes today's price off the earlier sell. The buy values start out unreachable, so no sale can happen before a real purchase. The answer is `sell2`.

On `prices = [2, 8, 1, 5]`:

| Price | buy1 | sell1 | buy2 | sell2 |
|---|---|---|---|---|
| start | none | 0 | none | 0 |
| 2 | -2 | 0 | -2 | 0 |
| 8 | -2 | 6 | -2 | 6 |
| 1 | -1 | 6 | 5 | 6 |
| 5 | -1 | 6 | 5 | 10 |

The last row gives 10: the first trade earns 6 and the second earns 4.

This takes O(n) time and O(1) space, one pass with four numbers.
