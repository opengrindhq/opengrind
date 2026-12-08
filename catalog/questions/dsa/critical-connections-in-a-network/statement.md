The network holds `n` servers, labelled 0 through `n - 1`. Some pairs of servers are joined by a two-way link. The network is connected at the start: every server can reach every other one through some chain of links.

A link is critical when removing it leaves at least one pair of servers with no route between them.

Given `n` and the list `connections`, where each entry `[a, b]` is a link between servers `a` and `b`, return every critical link. The links can come back in any order, and each link can be written with its two servers in either order.

## Constraints

- `2 <= n <= 10^5`
- `n - 1 <= connections.length <= 10^5`
- `0 <= a, b <= n - 1` and `a != b` for each link
- No link appears more than once.
