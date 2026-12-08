## One post-order walk that returns height and answer together

Define a helper that takes a node and returns two things: the height of its subtree (a leaf has height 1, and an empty side has height 0), and the root of the smallest subtree holding all the deepest nodes below it.

For a node, look at its two children:

- If the left side is taller, every deepest node lies on the left, so pass up the left side's answer, with the height plus one.
- If the right side is taller, do the same on the right.
- If both sides are equally tall, the deepest nodes are split between them. Only this node holds them all, so pass up this node.

The root's answer is the result. Each node is visited once, so the time is O(n). The recursion goes as deep as the tree, so the extra space is O(h).

With at most 500 nodes, a plainer method that finds the deepest nodes and then their common ancestor would also be fast enough. The single walk is the one to know, because it is the same idea with no second pass.

Walk through the first example, `root = [1, 2, 3, 4, 5, 6, 7, null, null, 8, 9]`:

| Node | Left side | Right side | Result (height, answer) |
|---|---|---|---|
| 4 | empty | empty | (1, 4) |
| 8 and 9 | empty | empty | (1, leaf) |
| 5 | (1, 8) | (1, 9) | tie, so (2, 5) |
| 2 | (1, 4) | (2, 5) | right is taller, so (3, 5) |
| 6 and 7 | empty | empty | (1, leaf) |
| 3 | (1, 6) | (1, 7) | tie, so (2, 3) |
| 1 | (3, 5) | (2, 3) | left is taller, so (4, 5) |

The answer is the subtree of 5: 5, 8 and 9.
