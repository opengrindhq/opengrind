There is a row of buildings. `heights[i]` is the height of building `i`, and every height is positive.

A person in building `p` may move to building `q` if `p < q` and `heights[p] < heights[q]`. A person can make any number of moves, and every move goes to the right.

You get queries. Query `[a, b]` means Alice starts in building `a` and Bob starts in building `b`. For each query, find the smallest index of a building that both of them can stand in after moving. A building where a person already stands counts as reachable for that person. If no building works, the answer is `-1`.

Return one answer per query, in order.

## Constraints

- `1 <= heights.length <= 5 * 10^4`
- `1 <= heights[i] <= 10^9`
- `1 <= queries.length <= 5 * 10^4`
- `queries[i].length == 2`
- `0 <= a, b < heights.length`
