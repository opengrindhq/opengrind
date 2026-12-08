A tree has `n` nodes, numbered from 0 to `n - 1`. The list `edges` gives its `n - 1` connections, one pair `[a, b]` per connection.

Once one node is picked as the root, every other node has exactly one parent: its neighbor on the path back to the root.

A hidden root is picked for the tree. A friend makes a list of guesses. Each guess is a pair `[u, v]` joined by one of the connections, and it claims that `u` is the parent of `v` under the hidden root. No two guesses are the same pair.

The friend only says that at least `k` of the guesses are correct. A node is a candidate root if, when that node is the root, at least `k` guesses are correct.

You are given `edges`, `guesses` and `k`. Return how many nodes are candidate roots, or 0 if there are none.

## Constraints

- `2 <= n <= 10^5`, where `n` is the number of nodes, so `edges` has `n - 1` pairs
- `1 <= guesses.length <= 10^5`
- `0 <= k <= guesses.length`
- Every guess is a connection of the tree.
