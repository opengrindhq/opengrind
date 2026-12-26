Balls are numbered from `0` to `limit`, so there are `limit + 1` of them. At the start, none of them has a color.

You are given `queries`, where `queries[i] = [ball, color]`. Query `i` paints ball `ball` with `color`. A ball keeps only the color from its most recent painting.

After each query, count the different colors that are on the balls at that moment. A color worn by several balls counts once. A ball with no color adds nothing.

Return an array `result` with one entry per query, where `result[i]` is the count after query `i`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= limit <= 10^9`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= queries[i][0] <= limit`
- `1 <= queries[i][1] <= 10^9`
