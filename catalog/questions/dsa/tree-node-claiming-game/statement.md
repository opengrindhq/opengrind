There are `n` nodes numbered from 0 to `n - 1`. Together they form a tree: `edges` lists the `n - 1` links between them, and each link `edges[i]` joins the two nodes `edges[i][0]` and `edges[i][1]`.

Node `start` is already claimed by the second player. Then the first player claims any node that is not claimed yet. After that, the second player moves next and the two players take turns. On a turn, a player claims one unclaimed node next to a node they already hold. A player with no such node passes. Play ends when every node is claimed, or when neither player can claim anything.

Return `true` if the first player can end with more nodes than the second player, when the first player picks the best first node and both players play as well as they can. Return `false` otherwise. Equal counts are not a win for the first player.

## Constraints

- `2 <= n <= 8`
- `edges.length == n - 1`
- `0 <= edges[i][0], edges[i][1] < n`
- `0 <= start < n`
- The edges form a tree.
