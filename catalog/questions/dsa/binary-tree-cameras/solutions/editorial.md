## Try every set of cameras

Try every set of nodes, starting with the empty set, then every single node, then every pair, and so on. A set works when every node is watched: it holds a camera, its parent holds one, or one of its children does. The first size that works is the answer.

This is correct. Its cost grows with the number of sets, which is exponential in the size of the answer. It is only practical for small trees. Every test here is small enough for it to finish, except the large ones.

## Bottom-up with three states per node

Work up from the leaves. Each node reports one of three states to its parent:

- **0, not watched yet.** No camera is on or under this node, and nothing below it can watch it. Its parent must put a camera on it.
- **1, has a camera.** Placing one here is needed, so it is counted.
- **2, watched by a child.** A child has a camera, so this node is covered and needs nothing more.

A node's state comes from its two children. If either child is not yet watched, this node gets a camera. Otherwise, if either child has a camera, this node is watched. Otherwise, it is not yet watched. A missing child counts as watched, so a leaf is not treated as needing a camera on itself. Finally, if the root is still not watched, it gets one more camera.

On `[0, 0, 0, 0]`, the root has a left child that has its own left child, and a right child that is a leaf.

- The bottom-left node is a leaf, so it is not yet watched (0).
- Its parent, the left child, sees a child that is not yet watched, so it gets a camera (1). Count 1.
- The right child is a leaf, so it is not yet watched (0).
- The root sees a child that is not yet watched, so it gets a camera (1). Count 2.
- The root has a camera, so nothing else is needed.

The answer is 2. The work is one visit to each node: O(n) time. The recursion goes as deep as the tree, so the space is O(h), where h is the height.
