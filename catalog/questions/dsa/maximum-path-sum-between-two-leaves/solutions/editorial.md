## Try every pair of leaves

List the path from the root down to each leaf. Take any two leaves. Their two root paths share a top part, down to the highest node they have in common. The path between the leaves is the rest of each root path, with that shared node counted once. Sum it, keep the largest sum, and return -1 if there are fewer than two leaves.

This is correct. Its cost grows fast: it checks every pair of leaves and adds up each path, which is `O(n^3)` time in the worst case, and it stores the root paths, which is `O(n^2)` space. At 500 nodes it is still fast enough to run.

## Best sum below each node, in one walk

Every path between two leaves turns around at one highest node. So ask each node one question: what is the largest sum going down from here to a leaf? A leaf answers with its own value. A node with one child adds its value to the child's answer. A node with two children has a full path: its value plus the best answer from each child. Both sides end at leaves, so record that total. Then pass up only the better side: the node's value plus the larger child answer.

Walk through `[2, 7, 5, 1, 9, null, 3]`. Leaves 1 and 9 answer 1 and 9. Node 7 has both children, so its candidate is 1 + 7 + 9 = 17, and it passes up 7 + 9 = 16. Leaf 3 answers 3, so node 5, which has only a right child, passes up 5 + 3 = 8. At the root, the candidate is 16 + 2 + 8 = 26. That is the best value, and the answer.

Each node is visited once, so this takes `O(n)` time. The recursion goes as deep as the tree, so it uses `O(h)` space, where `h` is the height.
