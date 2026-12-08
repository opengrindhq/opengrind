A binary tree is given as a list `tree` in level-order form. The root comes first. After each real node come the two entries for its children, left child first, with -1 for a missing child. Real nodes are read in list order: the first real node takes the next two entries as its children, the next real node takes the two after those, and so on. Missing entries at the end of the list count as missing children, so the list stops at the last real node.

Every node gets a horizontal position. The root is at position 0. A left child is one position left of its parent, and a right child is one position right. The distance of a node from the leftmost node is its position minus the smallest position in the tree. The root has depth 0, and each child is one deeper than its parent.

Return the values of all leaf nodes, meaning nodes with no children, in this order: smaller distance from the leftmost node first. If two leaves are the same distance away, the one with smaller depth comes first. If distance and depth both match, the one with smaller value comes first.

## Constraints

- `1 <= tree.length <= 100000`
- `tree[0]` is a real node, and `-1` only marks a missing child.
- Every real node value is between `0` and `10000`, inclusive.
