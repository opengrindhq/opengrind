There are `n` nodes labelled `0` to `n - 1`. Every node has exactly one outgoing edge: node `i` has an edge to node `edges[i]`. Several nodes can point at the same node, and a node can receive no edges at all.

The score of a node is the total of the labels of every node that points at it.

Return the label of the node with the highest score. If several nodes share the highest score, return the smallest of their labels.

## Constraints

- `n == edges.length`
- `2 <= n <= 10^5`
- `0 <= edges[i] < n`
- `edges[i] != i`
