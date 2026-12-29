There are `m` shops with `n` items each. Item `j` of shop `i` is worth `values[i][j]`. Within a shop, values never increase from left to right, and they may repeat.

Each day you buy exactly one item. Pick any shop that still has items, and take the rightmost item left in it. On day `d` you pay the item's value times `d`. The first day is day 1.

You buy every item, so this takes `m * n` days. Return the largest total you can spend.

<figure data-figure="question"></figure>

## Constraints
- `1 <= m <= 10`
- `1 <= n <= 10^4`
- `1 <= values[i][j] <= 10^6`
- Every row of `values` has the same length and never increases from left to right.
