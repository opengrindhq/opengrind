## Number the nodes like a heap

Give the root the number 1. A node numbered `p` has its left child numbered `2p` and its right child numbered `2p + 1`. Count the nodes first, then walk the tree and check that every node's number is at most that count.

A complete tree fills the numbers 1 to `n` exactly, with no gaps, so every number fits. A gap in the tree leaves some node with a number above `n`, and the walk finds it. This is O(n) time, but it needs two passes, and its recursion follows the height of the tree.

## Walk level by level and mark each gap

Walk the tree breadth-first with a queue. Put every child in the queue, including the missing ones, which are marked as empty. Keep one flag: has an empty spot been read yet?

- A real node read while the flag is off is fine. Its children join the queue.
- The first empty spot read turns the flag on.
- A real node read while the flag is on means the tree is not complete, so return false.

If the walk ends with no such node, the tree is complete.

On the third example, `root = [4, 2, 6, 1, 3, 5]`, the walk reads 4, 2, 6, 1, 3 and 5 with no empty spot yet. Then it reads the empty right child of 6. After that, only empty spots remain, so the tree is complete.

| Read | Node | Flag |
|---|---|---|
| 1 | 4 | off |
| 2 | 2 | off |
| 3 | 6 | off |
| 4 | 1 | off |
| 5 | 3 | off |
| 6 | 5 | off |
| 7 | empty spot | on |
| 8 onward | only empty spots | on, nothing to fail |

Each node enters the queue once, so this is O(n) time, and the queue holds at most one level plus its markers, so O(n) space.
