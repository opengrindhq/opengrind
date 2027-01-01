A tree has `n` nodes, numbered from `0` to `n - 1`. The list `edges` holds its `n - 1` edges. Each edge is a pair `[a, b]`, which says that nodes `a` and `b` are joined. The order inside the pair means nothing.

Once one node is picked as the root, every other node has exactly one parent: its neighbor on the path to the root.

One node is the root, but nobody tells you which. A friend makes a list of guesses about it. Each guess is a pair `[u, v]`, and it claims that `u` is the parent of `v`.

Your friend says only that at least `k` of the guesses are correct. So a node is a candidate root if picking it as the root makes at least `k` guesses correct.

The picture shows the fourth example, with `k = 3`.

<figure data-figure="question"></figure>

Given `edges`, `guesses` and `k`, return the number of candidate roots. Return `0` if there are none.

## Constraints

- `2 <= n <= 10^5`, and `edges` has `n - 1` pairs
- `1 <= guesses.length <= 10^5`
- `0 <= k <= guesses.length`
- Every guess is about two nodes joined by an edge.
- No guess appears twice, but `[u, v]` and `[v, u]` may both appear.
