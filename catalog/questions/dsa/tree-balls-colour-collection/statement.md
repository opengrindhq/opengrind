A tree has `n` nodes, numbered 0 to `n - 1`, joined by `n - 1` edges. Node `i` has an endless supply of balls of one colour, given by the letter `colours[i]`: `R` for red, `G` for green or `B` for blue. Each edge is a pair `[u, v]` in `edges`, and can be walked in either direction.

You start at node `start` and must end at node `finish`. The two may be the same node. Walking along one edge takes 1 unit of time. Picking up one ball from the node you are standing on also takes 1 unit. You may pass through a node without picking anything up, and visit a node more than once.

<figure data-figure="question"></figure>

Collect the same number of red, green and blue balls, at least one of each. Return the least total time for the walking and the picking. Return -1 if it can't be done.

## Constraints

- `2 <= n <= 20000`, where `n` is the length of `colours`
- `colours` has only the letters `R`, `G` and `B`
- `edges` has `n - 1` pairs, each joining two different nodes from 0 to `n - 1`, and together they connect every node
- `0 <= start < n` and `0 <= finish < n`
