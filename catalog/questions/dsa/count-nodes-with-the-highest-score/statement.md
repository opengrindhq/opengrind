A binary tree has `n` nodes, labelled from 0 to `n - 1`. Node 0 is the root, and every node has at most two children. The tree comes as a list, `parents`: entry `i` is the parent of node `i`, and `parents[0]` is -1. The labels are in no special order, so a parent can have a bigger label than its child.

Take one node out of the tree, together with its links. The rest falls into one or more pieces, each a connected group of nodes. The score of the removed node is the product of the piece sizes. A piece with no nodes doesn't count.

Each node is scored on the full tree. Return how many nodes share the highest score.

The picture shows the third example with node 5 taken out.

<figure data-figure="question"></figure>

## Constraints

- `2 <= parents.length <= 10^5`
- `parents[0]` is -1, and `0 <= parents[i] <= parents.length - 1` for every other `i`.
- `parents` describes a valid binary tree rooted at node 0.
