You are given two arrays, `sweet` and `expiry`, of the same length `N`. Sweet `i` has sweetness `sweet[i]` and expiry `expiry[i]`.

You are also given `Q` queries. Query `j` is `queries[j] = [X, Y]`.

For each query, count the indices `i` where `sweet[i]` is at least `X` and `expiry[i]` is strictly greater than `Y`.

Return one count per query, in the same order as the queries.

## Constraints

- `1 <= N <= 10^5`
- `1 <= Q <= 10^5`
- `0 <= sweet[i] <= 10^9` and `0 <= expiry[i] <= 10^9`
- `0 <= X <= 10^9` and `0 <= Y <= 10^9`
