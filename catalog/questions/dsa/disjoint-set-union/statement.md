Build a structure that tracks groups of elements, numbered `0` to `n - 1`, where no element belongs to two groups. At the start, each element forms a group of its own.

Support these operations:

- `DisjointSet(n)` creates the structure with `n` elements.
- `union_by_rank(u, v)` joins the group of `u` with the group of `v`. Decide which group root hangs under the other by comparing rank values. Joining two elements that already share a group changes nothing.
- `union_by_size(u, v)` does the same join, but decides the direction by comparing group sizes.
- `find(u, v)` answers `true` when `u` and `v` belong to one group, and `false` when they do not.

Every element belongs to the same group as itself.

## Constraints

- `1 <= n <= 10^4`
- `0 <= u, v < n` for every call.
- At most `5 * 10^4` calls are made to `union_by_rank`, `union_by_size` and `find` in total.
