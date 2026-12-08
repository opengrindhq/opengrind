## Insert one value at a time

Read the array from left to right. Treat the prefix seen so far as a heap. When a new value arrives at the end of the prefix, move it up: while its parent is smaller, swap them and go up a level. After each insert, the prefix is a max-heap.

This is correct. But a new value can climb all the way from the bottom to the root, and that happens for many values, so the total work is O(n log n).

## Sink each node from the last parent up to the root

Every index from `n / 2 - 1` down to 0 has at least one child. Start with the last such index and walk back to the root. At each index, compare the value with its two children. If a child is larger, swap with the larger child and keep sinking the value from its new position. Stop when the value is at least as large as both children.

The key fact is that when a node is reached, both of its subtrees are already heaps. Sinking its value fixes the whole subtree.

Take `[3, 1, 6, 5, 2, 4]`, which has six values, so the last parent is index 2. Index 2 holds 6, and its child 4 is smaller, so nothing moves. Index 1 holds 1, with children 5 and 2. The larger child, 5, swaps up: `[3, 5, 6, 1, 2, 4]`. Index 0 holds 3, with children 5 and 6. The larger child, 6, swaps up: `[6, 5, 3, 1, 2, 4]`. The 3 keeps sinking, since its child 4 is larger, giving `[6, 5, 4, 1, 2, 3]`, which is a max-heap.

Most nodes sit near the bottom, so their sinks are short. The total work is O(n) time and O(1) space.
