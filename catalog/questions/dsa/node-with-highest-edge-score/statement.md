A graph has `n` nodes, labelled `0` to `n - 1`. Each node has exactly one arrow leaving it. You are given `edges`, where `edges[i]` is the node that node `i` points at.

Several nodes may point at the same node. Some nodes may have nothing pointing at them.

The **edge score** of a node is the sum of the labels of all the nodes that point at it. If nothing points at a node, its score is `0`.

Return the label of the node with the highest edge score. If several nodes tie for the highest, return the smallest of their labels.

<figure data-figure="question"></figure>

## Constraints

- `n == edges.length`
- `2 <= n <= 10^5`
- `0 <= edges[i] < n`
- `edges[i] != i`, so no node points at itself
