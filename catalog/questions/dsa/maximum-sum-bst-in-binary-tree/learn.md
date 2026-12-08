## Pattern

Bottom-up post-order tree traversal returning composite subtree invariants.

## Key insight

A node can determine whether its subtree forms a valid Binary Search Tree in constant time if both children return their validation status, total sum, minimum key, and maximum key. By processing children before the parent in post-order, the entire tree is verified and measured in a single linear pass.

## Questions that lead there

1. What four pieces of information does a parent need from each child subtree to decide if its own subtree is a valid BST?
2. Why is top-down BST validation inefficient when computing subtree sums?
3. How do you represent the base case for a null child so that leaf nodes satisfy the bounds comparisons naturally?
4. What is the maximum sum if every node in the tree has a negative value?

## Traps

- **Validating BST by checking immediate children only.** Grandchild violations invalidate the whole subtree even if each parent-child edge is locally sorted. Run `grandchild-violation-trap`.
- **Ignoring empty BST with all-negative trees.** When every node has a negative key, the maximum sum is 0 from the empty BST. Run `all-negative-trap`.
- **Single negative node.** A single negative node must return 0 rather than the node's value. Run `single-negative-node`.

## Prerequisites

- Post-order binary tree traversal.
- Binary Search Tree invariants and range checking.
