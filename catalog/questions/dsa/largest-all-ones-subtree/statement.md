You are given a binary tree whose nodes hold 1 for land or 0 for water. A subtree is one node together with all of its descendants. A subtree is an island when every node in it holds 1.

Return the number of nodes in the largest island subtree. Return 0 if no subtree is an island.

The tree is given in level order: the root first, then each level from left to right, with null for each missing child. Trailing nulls may be left out.

## Constraints

- `1 <= tree length <= 10^5`
- Each non-null value is `0` or `1`.
