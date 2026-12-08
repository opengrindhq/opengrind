Two players, a Mouse and a Cat, play a chase on an undirected graph with `n` nodes numbered from `0` to `n - 1`. The graph is given as `graph`, where `graph[a]` lists every node `b` that shares an edge with node `a`.

Node `0` is a hole. The Mouse starts at node `1` and moves first. The Cat starts at node `2` and moves second.

On each turn, the player to move must travel along one edge from the node they are on. The Cat may never move into the hole. The Mouse may move into the hole, and either player may move onto the other player's node.

The game ends in one of these ways:

- The Cat wins if it is ever on the same node as the Mouse, including when the Mouse moves onto the Cat.
- The Mouse wins if it ever reaches the hole.
- The game is a draw if the same position appears again: the same node for each player, with the same player to move.
- The game is a draw if the player to move has no legal move.

Assume both players play as well as they can. Return `1` if the Mouse wins, `2` if the Cat wins, or `0` if the game is a draw.

## Constraints

- `3 <= graph.length <= 50`
- `1 <= graph[i].length < graph.length`
- `0 <= graph[i][j] < graph.length`
- `graph[i][j] != i`
- The values in each `graph[i]` are distinct.
- If `b` is in `graph[a]`, then `a` is in `graph[b]`.
