## Copy with the sides flipped

Build a new tree. Each new node takes the inverted right subtree as its left child and the inverted left subtree as its right child. The original is left untouched.

This visits every node once: O(n) time. It also builds n new nodes, so O(n) space. It works, but there is a way that reuses the nodes already there.

## Swap on the way back up

Invert the left subtree, invert the right subtree, and then swap the two results at the current node. Each subtree is finished before its parent touches it, so the parent only has to swap two pointers.

Take `[5, 3, 8, 1, 4]`. The recursion reaches node 3 first. Its children 1 and 4 swap, giving 3 the left child 4 and the right child 1. Node 8 has no children, so nothing changes there. Back at the root, the children 3 and 8 swap, giving the root the left child 8 and the right child 3. The result is `[5, 8, 3, null, null, 4, 1]`.

Each node is visited once and gets one swap: O(n) time. The recursion can go as deep as the tree, so O(n) space in the worst case, and no new nodes are built.
