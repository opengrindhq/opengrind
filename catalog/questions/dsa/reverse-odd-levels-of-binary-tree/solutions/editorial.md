## Swap mirrored pairs, level by level

On a perfect tree, the nodes on each level face each other in pairs: the leftmost with the rightmost, the next with the next one in, and so on. Reversing an odd level is the same as swapping the values in each of its pairs.

So walk the tree in pairs. Start with the root's two children, which form the outermost pair on level 1. Swap their values, then go one level down and handle two new pairs: the outer pair (the left child's left child with the right child's right child) and the inner pair (the left child's right child with the right child's left child). Pairs on even levels are only passed along. Pairs on odd levels are swapped, and so on down the tree.

Swapping only changes values, so the child pointers stay as they are while the walk goes on.

On the third example, values 10, 4, 6, 3, 5, 7, 9, 1, 2, 8, 11, 12, 13, 14, 15:

- Level 1 has one pair, (4, 6). Swapping gives 6 and 4.
- Level 2 has two pairs, (3, 9) and (5, 7). Level 2 is even, so nothing changes.
- Level 3 has four pairs: (1, 15), (2, 14), (8, 13) and (11, 12). Swapping each one reads 15, 14, 13, 12, 11, 8, 2, 1 across the level.

Time: each node is visited once, so O(n). Space: the recursion goes only as deep as the tree, so O(log n) for a perfect tree.
