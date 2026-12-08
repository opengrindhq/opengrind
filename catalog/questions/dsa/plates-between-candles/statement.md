A row runs from left to right. Each place in it holds a plate, written `*`, or a candle, written `|`. The row is the string `s`, indexed from 0.

You get a list of queries, where `queries[i] = [l, r]`. Each query looks only at the part of the row from index `l` to index `r`, both included. Inside that part, a plate counts when there is a candle on its left and another candle on its right, both inside the part.

For each query, count the plates that count, and return the answers in the same order as the queries.

## Constraints

- `3 <= s.length <= 10^5`
- `s` contains only `*` and `|`.
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= l <= r < s.length`
