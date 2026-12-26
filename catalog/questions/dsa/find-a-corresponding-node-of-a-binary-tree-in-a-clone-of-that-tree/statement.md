You are given two binary trees, `original` and `cloned`. The clone is a full copy of the original: it has the same shape and the same values, but its nodes are separate objects.

You are also given `target`, one node of the original tree. The picture shows the first example.

<figure data-figure="question"></figure>

Return the node of `cloned` that is in the same place as `target`. It must be the clone's own node, not the target and not a new node.

Do not change either tree.

## Constraints

- The number of nodes in `original` is between 1 and 10^4.
- Every node value is a different integer from 1 to 10^6.
- `target` is a node of `original`, never null.
