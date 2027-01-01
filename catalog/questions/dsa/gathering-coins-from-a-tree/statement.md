You are given a tree of `n` vertices, numbered from `0` to `n - 1`. `coins[i]` is `1` if vertex `i` holds a coin, and `0` if it doesn't. Each pair `[a, b]` in `edges` joins vertices `a` and `b`, and you can walk it in either direction.

Start at any vertex. Then do these two things as often as you like, in any order:

- Collect every coin that is at most two edges away from the vertex you are on.
- Walk along one edge to a neighbouring vertex.

You must collect every coin and end on the vertex where you started.

<figure data-figure="question"></figure>

Return the fewest edges you must walk. An edge walked twice counts twice. If no walk is needed, or there are no coins, return `0`.

## Constraints

- `1 <= n <= 3 * 10^4`, where `n` is `coins.length`
- `coins[i]` is `0` or `1`
- `edges.length` is `n - 1`
- Every edge joins two different vertices from `0` to `n - 1`, and the edges form a tree
