A binary tree is given by its root. Each node holds an integer and has at most two children, a left one and a right one.

Call a node a leaf when it has no children. A leaf counts as a left leaf when it is the left-hand child of its parent. The root never counts as a left leaf, because it has no parent.

Add up the values of all the left leaves and return the total. If there are none, return 0.

## Constraints

- `1 <= number of nodes <= 1000`
- `-1000 <= value <= 1000` for every node
