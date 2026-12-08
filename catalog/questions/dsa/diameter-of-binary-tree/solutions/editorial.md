## Measure the bend at every node

Any path between two nodes has a highest point, a node where the path turns. From that node the path goes down one side, then down the other side. So the length of the longest path that bends at a node is the height of its left side plus the height of its right side, where height counts the nodes on the way down.

Measure that sum at every node and keep the largest. Every path is counted at its top node, so the answer is correct. The cost comes from measuring heights again for each node. On a balanced tree that is cheap, but on a long lopsided tree it is O(n²) in the worst case.

## Heights with a running best

Do the same thing in one walk. Each node asks its children for their heights, then does two things. It adds the two child heights and updates the best if that sum is larger. Then it returns one more than the taller child, which is its own height.

Take the tree with root 4 that has only a left child, 6. Node 6 has children 1 and 9, and 9 has children 2 and 8. The walk reaches the leaves 1, 2 and 8 first, each with height 1. Node 9 sees heights 1 and 1, so its bend is 2, and it returns 2. Node 6 sees a height of 1 on the left and 2 on the right, so its bend is 3, and it returns 3. At node 4, the right side is empty, so the bend is 3. The best over all nodes is 3, which is the answer.

Each node is visited once, so the time is O(n). The space is the depth of the recursion, O(h).
