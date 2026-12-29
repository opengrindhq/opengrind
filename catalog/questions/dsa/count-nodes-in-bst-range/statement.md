You are given the root of a binary search tree with `N` nodes. Every node holds a different integer. Smaller values are on a node's left, and larger ones are on its right.

You also get `Q` queries. Query `i` is the range from `lows[i]` to `highs[i]`, and both ends count. For each query, count the nodes whose value lies inside that range.

<figure data-figure="question"></figure>

Return one count per query, in the same order as the queries. A range that holds no node gives `0`. The tree may be very unbalanced: it can be a single long chain.

## Constraints

- `1 <= N <= 10^5`
- `1 <= Q <= 10^5`
- `-10^9 <= value of every node <= 10^9`
- `-10^9 <= lows[i] <= highs[i] <= 10^9`
