There are `n` nodes numbered from 0 to `n - 1`. Together they form a tree: `edges` lists the `n - 1` links between them, and each link `edges[i]` joins the two nodes `edges[i][0]` and `edges[i][1]`.

Two players claim nodes. The second player already holds node `start`. Then:

1. The first player claims any one free node.
2. The second player moves next, and from then on the players take turns.
3. On a turn, a player claims one free node that is linked to a node they already hold. A player who has no such node passes, and the other player carries on.

The game ends when every node is claimed, or when neither player can claim anything.

Both players play as well as they can. Return `true` if the first player can end with more nodes than the second player, and `false` otherwise. Equal counts are not a win.

The picture shows the second example. The second player holds node 0, so the other four nodes are cut off from each other.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 8`
- `edges.length == n - 1`
- `0 <= edges[i][0], edges[i][1] < n`
- `0 <= start < n`
- The edges form a tree.
