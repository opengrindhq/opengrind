A network has `n` servers, numbered `0` to `n - 1`. Each entry `[a, b]` in `connections` is a two-way link between servers `a` and `b`. At the start, every server can reach every other one over the links.

A link is critical if removing it leaves at least two servers with no route between them.

Return every critical link. The links can come back in any order, and each link can be written either way round. If no link is critical, return an empty list.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `n - 1 <= connections.length <= 10^5`
- `0 <= a, b <= n - 1` and `a != b` for each link
- No two servers are joined by more than one link.
