You get a binary search tree with `N` nodes. Every node holds a different integer.

You also get `Q` queries. Query `i` is a range from `lows[i]` to `highs[i]`, and both ends count. For each query, count the nodes whose value lies inside that range.

Return one count per query, in the same order as the queries.

## Constraints

- `1 <= N <= 10^5`
- `1 <= Q <= 10^5`
- `-10^9 <= value of every node <= 10^9`
- `-10^9 <= lows[i] <= highs[i] <= 10^9`
