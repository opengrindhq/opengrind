A company has `n` branches, numbered from `0` to `n - 1`. Roads join some pairs of branches. Each road has a length and can be used in both directions. With every branch open, any branch can reach any other.

The company chooses a set of branches to close: none, some or all of them. A closed branch takes its roads out of use, so a route can only pass through open branches. The distance between two open branches is the length of the shortest route that is left between them.

A set of closed branches is valid when every two open branches are at most `max_distance` apart. If two open branches can't reach each other, the set is not valid. If no branch or only one branch is open, there is no pair to check, so the set is valid.

Return the number of valid sets of closed branches.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10`
- `1 <= max_distance <= 10^5`
- `0 <= roads.length <= 1000`
- `roads[i]` has length 3 and reads `[u, v, w]`: a road of length `w` between branches `u` and `v`
- `0 <= u, v <= n - 1` and `u != v`
- `1 <= w <= 1000`
- Several roads may join the same pair of branches.
- Every branch can reach every other branch when all branches are open.
