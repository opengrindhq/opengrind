The string `s` is a row of plates and candles, indexed from 0. A plate is `*` and a candle is `|`.

You also get a list of queries. Each query `[l, r]` looks only at the part of the row from index `l` to index `r`, both included. A plate in that part counts when the part also has a candle somewhere to its left and a candle somewhere to its right.

<figure data-figure="question"></figure>

Return a list with the number of plates that count for each query, in the order of `queries`. When no plate counts, the number is 0.

## Constraints

- `3 <= s.length <= 10^5`
- `s` contains only `*` and `|`.
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= l <= r < s.length`
