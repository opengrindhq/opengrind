A binary search tree stores numbers so that every node's left subtree holds smaller values and its right subtree holds larger ones.

Given the root of such a tree, change its shape so that all the nodes form one chain, from the smallest value to the largest. Reuse the existing nodes. Afterwards, every node has no left child, and every node except the last has exactly one right child, the node holding the next value. Return the new root.

## Constraints

- The number of nodes is in the range `[1, 100]`.
- `0 <= Node.val <= 1000`
- All values are different.
