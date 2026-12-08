A search tree has been damaged: its root is given to you, and every value in it is different. Two nodes had their values exchanged by mistake, so the tree no longer follows the search-tree ordering.

Restore the tree by swapping those two values back. Do not change the shape of the tree: every node stays where it is, and only the values move. The function returns nothing. The tree itself is the result.

## Constraints

- The number of nodes is in the range `[2, 1000]`.
- `-2^31 <= Node.val <= 2^31 - 1`
- All values in the tree are distinct.
