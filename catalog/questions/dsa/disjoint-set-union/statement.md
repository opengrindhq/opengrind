Build a structure that keeps `n` elements, numbered `0` to `n - 1`, in sets. Every element is in exactly one set. At the start, each element is in a set of its own.

<figure data-figure="question"></figure>

Support these operations:

- `DisjointSet(n)` creates the structure with `n` elements.
- `union_by_rank(u, v)` joins the set of `u` and the set of `v` into one. It uses rank to decide which set is attached to the other. A set starts at rank 0, and the rank goes up by one when two sets of equal rank join.
- `union_by_size(u, v)` makes the same join, but attaches the set with fewer elements to the other.
- `find(u, v)` returns `true` when `u` and `v` are in the same set, and `false` when they are not.

Both unions change nothing when `u` and `v` already share a set. They return nothing, and `find` gives the same answers whichever one was used. An element is always in the same set as itself.

## Constraints

- `1 <= n <= 10^4`
- `0 <= u, v < n` for every call.
- At most `5 * 10^4` calls are made to `union_by_rank`, `union_by_size` and `find` in total.
