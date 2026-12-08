Pick any node in a binary tree and exchange its two children, together with everything beneath them. That single action is a flip. Two trees are called flip equivalent when repeated flips, at any nodes, can turn one of them into the other.

You receive two binary trees, with top nodes `root1` and `root2`. Output `true` when they are flip equivalent, and `false` when they are not.

## Constraints

- The number of nodes in each tree is in the range `0` to `100`.
- The values in each tree are different from each other, and each is in the range `0` to `99`.
