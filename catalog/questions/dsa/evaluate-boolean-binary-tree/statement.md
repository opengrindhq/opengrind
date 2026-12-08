The input is the top node of a tree in which each node is either a leaf or has exactly two children. Every leaf holds either 0 or 1, meaning false or true. Every other node holds either 2 or 3. A node with value 2 is an OR, and a node with value 3 is an AND.

A node's answer comes from combining the answers of its two children with its operation. A leaf's answer is simply its own value.

Return the answer at the top node.

The tree is given in level order, with null standing in for each missing child.

## Constraints

- The tree has between 1 and 1000 nodes.
- Each node holds 0, 1, 2 or 3.
- Every node has either zero or two children.
- Leaves hold 0 or 1. Every other node holds 2 or 3.
