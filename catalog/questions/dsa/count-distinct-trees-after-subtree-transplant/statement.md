Two rooted trees are given as parent arrays: `first_parent` for tree 1 and `second_parent` for tree 2. Entry `i` is the parent of node `i`, and the root's entry is `-1`. Nodes are numbered from 0.

Make a new tree with one pick from each:

- Pick any node `U` of tree 2. Its branch is `U` with everything below it.
- Pick any leaf `L` of tree 1, a node with no children. Hang a copy of the branch on `L`, so that `U` becomes the only child of `L`.

A tree with a single node has one leaf, its root.

Two trees have the same shape when one can be turned into the other by reordering the children of any nodes. Node numbers don't matter. Return how many different shapes all the picks can make.

<figure data-figure="question"></figure>

## Constraints

- `1 <= first_parent.length <= 60`
- `1 <= second_parent.length <= 60`
- In each array exactly one entry is `-1`, and following parents from any node reaches that root.
