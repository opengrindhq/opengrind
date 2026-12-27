You are given `root`, the root of a binary tree, and `target`, the value of one of its nodes. No two nodes hold the same value. The tree is not a search tree, so values can sit in any order. Nodes have no links to their parents.

An inorder traversal visits a node's whole left subtree, then the node, then its whole right subtree. The same rule applies inside each subtree.

Return the value of the node visited right after the target. If the target is the last node visited, return -1.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 100,000 nodes. It can be one long chain.
- Each value is an integer from 1 to 1,000,000,000.
- `target` is always the value of a node in the tree.
