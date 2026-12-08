A company has `n` branches, numbered from `0` to `n - 1`. Some pairs of branches are joined by roads, and each road has a length. With every branch open, any branch can reach any other branch.

The company chooses a set of branches to close. It may close none, some, or all of them. A closed branch takes its roads out of use, so open branches can only travel along roads that join two open branches. The distance between two open branches is the length of the shortest route between them over those usable roads. If no route exists, the two branches are not within any limit.

The company wants every two open branches to be within `max_distance` of each other. A set of closed branches is valid when this holds. An empty set of open branches, and a single open branch, both count as valid, since there is no pair to check.

Return the number of valid sets of closed branches.

## Constraints

- `1 <= n <= 10`
- `1 <= max_distance <= 10^5`
- `0 <= roads.length <= 1000`
- `roads[i]` has length 3 and reads `[u, v, w]`
- `0 <= u, v <= n - 1` and `u != v`
- `1 <= w <= 1000`
- Several roads may join the same pair of branches.
- Every branch can reach every other branch when all branches are open.
