Two binary trees, `root1` and `root2`, are given. Lay one over the other so that nodes in the same place line up. Where both trees have a node in the same place, the combined tree gets one node there whose value is the sum of the two. Where only one tree has a node, the combined tree keeps that node together with everything hanging below it.

The overlay starts at the two roots. Return the root of the combined tree, or an empty tree when both inputs are empty.

## Constraints

- `root1` and `root2` each have between 0 and 2000 nodes.
- Each node value is between -10^4 and 10^4.
