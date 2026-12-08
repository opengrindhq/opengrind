You are given a list `values` of `N` integers and a limit `limit`. Positions are numbered from 1 and follow the original order of the list.

A subsequence is any choice of positions, kept in their original order. Choosing `k` positions makes a subsequence of length `k`. Its score is the sum, over every chosen position `i`, of `i * k + values[i - 1]`.

Return the largest `k` for which some subsequence of length `k` has a score at most `limit`. If even the cheapest single position scores above `limit`, return 0.

## Constraints

- `1 <= N <= 10^5`, where `N` is the length of `values`
- `0 <= values[i] <= 10^4`
- `0 <= limit <= 10^9`
