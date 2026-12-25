There is a row of buildings. `heights[i]` is the height of building `i`.

A person in building `p` may move to building `q` if `p < q` and `heights[p] < heights[q]`. So every move goes right, onto a strictly taller building. A person can make any number of moves, or none.

You also get a list of queries. In query `[a, b]`, Alice starts in building `a` and Bob starts in building `b`. The two may start in the same building, and either one may be further left.

For each query, find the smallest index of a building where both can end up. If there is no such building, the answer is `-1`.

Return one answer per query, in order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= heights.length <= 5 * 10^4`
- `1 <= heights[i] <= 10^9`
- `1 <= queries.length <= 5 * 10^4`
- `queries[i].length == 2`
- `0 <= a, b < heights.length`
