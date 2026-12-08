## Turn the left side over from the bottom

Only the left side moves. Each node on it becomes the right child of the node below it, and the old right child of each node moves into the left slot that the node below has just left empty.

Work from the bottom. Turn the left child's subtree first, using the same steps. When that returns, the old left child has no left child left, so its left slot is free. Now move the old right child into that free slot, and move the old root into the right slot. Clear the old root's two links so that no loop is left behind.

Take the tree `[7, 4, 9, 2, 5]`. The left side is 7, 4, 2. Node 2 has no left child, so it becomes the new root. At node 4, its right child 5 moves to the left of 2, and 4 moves to the right of 2. At node 7, its right child 9 moves to the left of 4, and 7 moves to the right of 4. The answer has 2 at the top, with 5 on its left and 4 on its right. Node 4 has 9 on its left and 7 on its right.

Each node is moved once, so the time is O(n) for `n` nodes. The steps go as deep as the left side, so the extra space is O(h) for the height `h`. A loop over the same steps does the same work with O(1) extra space.
