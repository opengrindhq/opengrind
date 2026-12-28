You are given the root of a binary search tree and a list of integers, `queries`. Every value in the tree is different. Smaller values are on a node's left, and larger ones are on its right.

For each query `q`, find two values in the tree:

- `lower`: the largest value that is at most `q`, or `-1` if there is none.
- `upper`: the smallest value that is at least `q`, or `-1` if there is none.

If `q` itself is in the tree, both are `q`.

<figure data-figure="question"></figure>

Return one pair `[lower, upper]` for each query, in the same order as the queries. The tree may be very unbalanced: it can be a single long chain.

## Constraints

- The tree has between `2` and `10^5` nodes.
- `1 <= node value <= 10^6`
- `1 <= queries.length <= 10^5`
- `1 <= queries[i] <= 10^6`
