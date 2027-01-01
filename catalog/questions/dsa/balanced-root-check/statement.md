You are given a binary tree as a list of integers, `values`, in level order. Return `true` if the left branch under the root is as deep as the right branch, and `false` if not.

The depth of a branch is the number of nodes on its longest route down. An empty branch has depth 0, and a single node has depth 1. Only the two branches under the root are compared. It doesn't matter if a node lower down is lopsided.

The list describes the tree like this:

- The first entry is the root. If it is `-1`, there is no tree, both branches are empty, and the answer is `true`.
- After it, every node has two entries: its left child, then its right child. A `-1` means that child is missing.
- These pairs come in the order the nodes appear in the list: the root's pair first, then the next node's, and so on.
- A missing child has no entries of its own.

Values can repeat, and they don't affect the answer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= values.length <= 100000`
- `values.length == 1 + 2 * (number of nodes)`
- Every node has a value from `0` to `10,000`.
