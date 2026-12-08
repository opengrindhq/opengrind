A binary tree has `n` nodes, labelled from 0 to `n - 1`. Node 0 is the root. Every node has at most two children. The tree comes as the list `parents`: entry `i` names the parent of node `i`, and `parents[0]` is -1. The labels are in no special order, so a parent can have a bigger label than its child.

Take one node out of the tree, together with its edges. What is left falls into one or more non-empty pieces, each a connected group of nodes. The score of that node is the product of the piece sizes.

Return how many nodes share the highest score.

## Constraints

- `2 <= parents.length <= 10^5`
- `parents[0]` is -1, and `0 <= parents[i] <= parents.length - 1` for every other `i`.
- `parents` describes a valid binary tree rooted at node 0.
