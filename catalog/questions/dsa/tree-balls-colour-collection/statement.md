A tree has `n` nodes, numbered 0 to `n - 1`, joined by `n - 1` edges. Each node holds an endless supply of balls of one colour: node `i` holds the colour `colours[i]`, which is `R`, `G` or `B`. Each edge is a pair `[u, v]` in `edges`.

You start at node `start`. Walking along one edge takes 1 unit of time. Picking up one ball takes 1 unit of time. You can pick up balls only at the node you are standing on, and only the colour that node holds. You must finish at node `finish`.

Collect the same number of red, green and blue balls, at least one of each, and end at `finish`. Return the least total time this takes, counting walking and picking. Return -1 if it can't be done.

## Constraints

- `2 <= n <= 20000`, where `n` is the length of `colours`
- `colours` has only the letters `R`, `G` and `B`
- `edges` has `n - 1` pairs, each joining two different nodes from 0 to `n - 1`, and together they connect every node
- `0 <= start < n` and `0 <= finish < n`
