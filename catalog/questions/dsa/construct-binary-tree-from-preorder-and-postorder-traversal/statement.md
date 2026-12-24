You are given two lists of the values in one binary tree. Every value in the tree is different.

- `preorder` lists the root first, then its whole left side, then its whole right side.
- `postorder` lists the whole left side first, then the whole right side, then the root.

Each side is itself listed in the same way.

<figure data-figure="question"></figure>

Build a binary tree whose preorder and postorder lists are exactly these two, and return its root. More than one tree may fit. Any tree that fits both lists is accepted.

## Constraints

- `1 <= n <= 30`, where `n` is the number of nodes.
- Both lists have length `n`.
- Every value is an integer from 1 to `n`, and no value appears twice in a list.
- The two lists come from the same tree.
