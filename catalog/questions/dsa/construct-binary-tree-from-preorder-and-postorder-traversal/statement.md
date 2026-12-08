A binary tree has distinct values. Its preorder list writes the root first, then the whole left side, then the whole right side. Its postorder list writes the whole left side first, then the whole right side, then the root.

You are given the preorder list and the postorder list of one such tree. Build a binary tree whose preorder and postorder lists are exactly these two. More than one tree can fit the same two lists. Any of them is a correct answer.

Return the root of the tree you build.

## Constraints

- `1 <= n <= 30`, where `n` is the number of nodes.
- Both lists have length `n`.
- Every value is an integer from 1 to `n`, and no value appears twice within a list.
- The two lists describe the same tree.
