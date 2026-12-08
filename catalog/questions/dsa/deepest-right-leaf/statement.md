Given a binary tree, find its deepest right leaf. A right leaf is a node with no children that is the right child of its parent. The root is never a right child. Depth counts edges from the root, so the root has depth 0.

If several right leaves share the greatest depth, return the one furthest right when the tree is drawn with left children on the left. If the tree has no right leaf, return `-1`.

The tree is given as a list in the order of its levels, top to bottom and left to right within each level. Use `null` for a missing child, but write nothing for the children of a missing node: each node that exists takes the next two entries as its left and right child. Leave out the nulls at the end of the list.

## Constraints

- The tree has at least 1 and at most 100,000 nodes.
- Each node value is an integer from 0 to 10,000.
- The list has at most 200,000 entries, nulls included.
