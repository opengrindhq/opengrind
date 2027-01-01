You have `N` sweets. Sweet `i` has sweetness `sweet[i]` and expiry `expiry[i]`. Values can repeat.

You are also given `Q` queries. Query `j` is `queries[j] = [X, Y]`. A sweet counts for it when both of these hold:

- its sweetness is at least `X`
- its expiry is strictly greater than `Y`

<figure data-figure="question"></figure>

For each query, count the sweets that pass both tests. Return the counts in the same order as the queries.

## Constraints

- `1 <= N <= 10^5`, and `sweet` and `expiry` both have length `N`
- `1 <= Q <= 10^5`
- `0 <= sweet[i] <= 10^9` and `0 <= expiry[i] <= 10^9`
- `0 <= X <= 10^9` and `0 <= Y <= 10^9`
