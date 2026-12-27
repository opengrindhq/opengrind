A Mouse and a Cat play a chase on an undirected graph. The nodes are numbered from `0` to `n - 1`, and `graph[a]` lists every node that shares an edge with node `a`.

Node `0` is a hole. The Mouse starts at node `1` and moves first. The Cat starts at node `2`, and then they take turns. The picture shows the fourth example.

<figure data-figure="question"></figure>

On their turn, a player must move along one edge from the node they are on. The Mouse may move into the hole, but the Cat never may. Either player may move onto the other's node.

The game ends in one of these ways:

- The Mouse wins if it reaches the hole.
- The Cat wins if both are on the same node, even when it was the Mouse that moved there.
- The game is a draw if a position repeats: the same node for each player, with the same player to move.
- The game is a draw if the player to move has no legal move.

Both players play as well as they can. Return `1` if the Mouse wins, `2` if the Cat wins, or `0` if the game is a draw.

## Constraints

- `3 <= graph.length <= 50`
- `1 <= graph[i].length < graph.length`
- `0 <= graph[i][j] < graph.length`
- `graph[i][j] != i`
- The values in each `graph[i]` are distinct.
- If `b` is in `graph[a]`, then `a` is in `graph[b]`.
