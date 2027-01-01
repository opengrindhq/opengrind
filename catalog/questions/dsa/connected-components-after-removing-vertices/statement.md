There are `n` kingdoms, labelled `0` to `n - 1`, and a list of two-way roads. Each road `[u, v]` joins kingdoms `u` and `v`. The kingdoms listed in `invaders` are invaded. An invaded kingdom is removed, and so is every road attached to it.

Two surviving kingdoms are in the same group when you can travel between them using only the roads that remain. A survivor with no road left is a group on its own.

Return the groups. List the kingdoms of each group in ascending order, and list the groups in ascending order of their smallest kingdom. If every kingdom is invaded, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `0 <= edges.length <= 10^5`
- Each edge is `[u, v]` with `0 <= u, v < n` and `u != v`. The same pair may appear more than once.
- `invaders` holds distinct kingdom numbers from `0` to `n - 1`, in any order. It may be empty.
