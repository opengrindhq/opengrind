You are given the `root` of a binary tree and two values in it, `source` and `destination`. Count the turns on the path between their nodes.

The path is the one route along the edges that visits no node twice. It may go up, down, or up and then down.

Every edge has a label:

- `L` if it joins a node to its left child.
- `R` if it joins a node to its right child.

The label stays the same whether you walk the edge up or down. A turn is a node on the path where the edge before it and the edge after it have different labels.

<figure data-figure="question"></figure>

The tree is given in level order, with `null` for a missing child.

Return the number of turns. If `source` and `destination` are the same, the path has no edges, so return 0.

## Constraints

- The tree has from 1 to 100,000 nodes.
- Node values are distinct integers from -100,000 to 100,000, in no particular order.
- `source` and `destination` are both values in the tree.
