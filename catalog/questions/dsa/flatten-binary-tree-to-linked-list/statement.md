A binary tree is given by its root. Each node holds an integer, and it has at most one left child and at most one right child.

Rearrange the tree in place so that it becomes one long chain. Each node's right child must be the next node in the chain, and every left child must be empty. The chain lists the nodes in the order a pre-order walk visits them: a node first, then everything in its left subtree, then everything in its right subtree.

The tree is given as a list in level order: the root first, then the two child slots of each node in turn, with `null` for a missing child. Trailing `null` entries are left out. Change the tree you are given. The function returns nothing, and the tree is read back afterwards in the same form. An empty tree stays empty.

Once you have a working answer, see whether you can do it with only a fixed amount of extra memory beyond the tree itself.

## Constraints

- The tree has between 0 and 2000 nodes.
- Each value is between -100 and 100, inclusive.
