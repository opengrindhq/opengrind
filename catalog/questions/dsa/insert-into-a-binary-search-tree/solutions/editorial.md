## Walk down and attach a leaf

Start at the root. Compare the new value with the node you are on. If the value is smaller, move to the left child. If it is larger, move to the right child. Keep going until the child you need is missing. Attach a new node with the value there, and return the root.

The values are unique and the new value is not in the tree, so every comparison goes one way or the other, and the walk always ends at a missing child. The walk follows one path down, so it costs O(h) time, where h is the height of the tree. Each step is constant work, and the loop keeps only one node in hand, so the space is O(1).

The case of an empty tree is separate. The new node is the whole tree, and it is returned at once.

The statement fixes the rule above, so there is one correct tree for each input. Any other valid search tree would be a different answer, so the shape is exact.

Take the first example, `[8, 3, 10, 1, 6, null, 14]` with 4 added. At 8, the value 4 is smaller, so the walk goes left to 3. At 3, the value is larger, so it goes right to 6. At 6, the value is smaller, and 6 has no left child. The new node becomes the left child of 6. Written out level by level, the tree is `[8, 3, 10, 1, 6, null, 14, null, null, 4]`.

The height of a balanced tree is about log n, so an insert is fast on a tree that stays balanced. A tree built from sorted values is a single chain, and then the walk costs O(n).
