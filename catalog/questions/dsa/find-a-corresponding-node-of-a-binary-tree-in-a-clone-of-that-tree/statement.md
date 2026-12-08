You are given two binary trees, `original` and `cloned`. The clone is a full copy of the original: it has the same shape and the same values, but its nodes are separate objects.

You are also given `target`, one node of the original tree.

Return the node in `cloned` that matches `target`, meaning the node at the same place in the clone.

Do not change either tree or the target. The answer must be a node that belongs to the clone, not a new node.

## Constraints

- The number of nodes in `original` is between 1 and 10^4.
- Every node value is a different integer from 1 to 10^6.
- `target` is a node of `original`, never null.
