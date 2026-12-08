## Walk the three parts separately

The outline has four parts, but only three need a walk. The root is added first. The left side, the leaves and the right side each come from their own walk.

The left side is a short chain. Start at the root's left child. While the current node is not a leaf, add it to the answer and move to its left child, or to its right child if it has no left child. Stop at the first leaf, because leaves belong to the next part.

The leaves are found with one walk over the whole tree, starting from the root's two children, so the root is never counted as a leaf. Visit the left subtree before the right one, and add each leaf as it is reached. That gives the leaves from left to right.

The right side is found the same way, but it walks down to the right child first. Its nodes are collected from the top down, so they are reversed before they are added to the answer.

Take the tree `[6, 2, 8, 1, 4, null, 9]`. The root is 6. The left side is 2, because 2 is not a leaf and its next node, 1, is a leaf. The leaves are 1, 4 and 9. The right side is 8, because 8 is not a leaf and its next node, 9, is a leaf. The answer is `[6, 2, 1, 4, 9, 8]`.

Each node is visited at most once, so the time is O(n) for `n` nodes. The leaf walk uses extra space for the height of the tree, and the output holds the answer.
