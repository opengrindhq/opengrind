Balls are numbered from `0` to `limit`. At the start, none of them has a color.

You are given `queries`, where `queries[i] = [ball, color]`. Query `i` paints ball `ball` with `color`. A ball keeps only the color from its most recent painting.

After each query, count the number of different colors that are on the balls right now. A ball with no color adds nothing to the count.

Return an array `result` with one entry per query, where `result[i]` is the count after query `i`.

## Constraints

- `1 <= limit <= 10^9`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= queries[i][0] <= limit`
- `1 <= queries[i][1] <= 10^9`
