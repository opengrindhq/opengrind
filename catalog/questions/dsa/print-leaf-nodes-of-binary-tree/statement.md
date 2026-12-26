A binary tree is given as a list `tree` in level-order form, and the root comes first. Go through the real nodes in list order. Each one takes the next two unused entries as its left and right child, and -1 means that child is missing. A missing child takes no entries of its own. When the list has run out, any children still to be read are missing.

Every node sits in a column. The root is in column 0. A left child is one column left of its parent, and a right child is one column right. The distance of a node from the leftmost node is its column minus the smallest column in the tree. The root has depth 0, and each child is one deeper than its parent.

A leaf is a node with no children. Return the values of all the leaves in this order:

- Smaller distance from the leftmost node first.
- At the same distance, smaller depth first.
- At the same distance and depth, smaller value first.

Equal values can repeat, and every leaf is listed.

<figure data-figure="question"></figure>

## Constraints

- `1 <= tree.length <= 100000`
- `tree[0]` is a real node, and `-1` only marks a missing child.
- Every real node value is between `0` and `10000`, inclusive.
