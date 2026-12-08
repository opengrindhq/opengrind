There are `n` kingdoms labelled 0 through `n - 1`, and a list of two-way roads. Each road is given as `[u, v]`, meaning it joins kingdoms `u` and `v`. The kingdoms listed in `invaders` are invaded. An invaded kingdom is removed, and so is every road attached to it.

Among the kingdoms that are not invaded, group together those that can reach each other using only the roads that remain. Return these groups. Each group must list its kingdoms in ascending order, and the groups must appear in ascending order of their smallest kingdom. If every kingdom is invaded, return an empty list.

## Constraints

- `1 <= n <= 10^5`
- `0 <= edges.length <= 10^5`
- Each edge is `[u, v]` with `0 <= u, v < n` and `u != v`. The same pair may appear more than once.
- `invaders` holds distinct kingdom numbers from 0 to `n - 1`. It may be empty.
