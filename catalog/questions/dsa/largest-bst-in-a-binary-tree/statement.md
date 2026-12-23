You are given the root of a binary tree. Find its largest subtree that is a binary search tree, and return the number of nodes in it.

A subtree is a node together with everything below it. In a binary search tree, this holds at every node: all values in its left subtree are strictly smaller than its own, and all values in its right subtree are strictly larger.

<figure data-figure="question"></figure>

Values may repeat in the tree. A single node counts as a search tree, so the answer is at least 1.

## Constraints
- `1 <= number of nodes <= 10^4`
- `1 <= Node.val <= 10^5`
