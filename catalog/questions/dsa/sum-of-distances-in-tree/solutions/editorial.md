## Walk out from every node

For each node, run a breadth-first walk over the whole tree. The walk reaches each other node once, and its distance from the start is the number of steps it took. Add those distances up for that node. Doing this for every node gives every answer.

This is O(n²) time and O(n) space. At 30,000 nodes it does far more work than the problem needs, because each walk repeats most of the work of the walks before it.

## Count each subtree, then move the totals to the children

Root the tree at node 0. For every node, count the nodes in the part of the tree below it, its subtree. Also add up the distances from node 0 to every node, which gives the answer for node 0.

Now take one edge, from a parent to a child. Going across it changes the distance to every node. The `size` nodes below the child get one step closer, and the other `n - size` nodes get one step further. So the child's answer is the parent's answer plus `(n - size) - size`, which is `n - 2 × size`.

Each node is counted once and passed down once, so the work is O(n) time and O(n) space. The walks go level by level, not by recursion, so a long line of nodes can't run out of depth.

Walking through the line `0 - 2 - 1` (edges `[0, 2]` and `[2, 1]`):

- Rooted at 0, the subtree sizes are 3 for node 0, 2 for node 2, and 1 for node 1.
- The distances from node 0 are 0, 1 and 2, which total 3. So `answer[0] = 3`.
- Node 2 is a child of 0 with size 2: `answer[2] = 3 + 3 - 4 = 2`.
- Node 1 is a child of 2 with size 1: `answer[1] = 2 + 3 - 2 = 3`.

So `answer[1] = 3`, and the answer is `[3, 3, 2]`.
