## Insert, then repair on the way up

Insert each value the way a plain binary search tree does: go left when the value is smaller than the node's value, otherwise go right, and hang a new leaf at the end. Then walk back up the same path. At each node, update its height and compare its two subtree heights. A difference of at most one is fine. A difference of two means that node is lopsided, and it is repaired right there.

The repair takes one lift when the new value went down the outer side of the heavy child: left of a left child, or right of a right child. It takes two lifts when the value went down the inner side. Each lift moves a few nodes, and their heights are updated afterwards.

Only nodes on one path change height, and the tree stays about log N tall, so one insert costs O(log N). For N values that is O(N log N) time. The nodes and their stored heights take O(N) space.

Walkthrough on `10, 20, 30, 40, 50, 25`:

| Inserted | Tree after the insert and any repair (level order) |
|---|---|
| 10 | 10 |
| 20 | 10, null, 20 |
| 30 | 20, 10, 30 (node 10 leaned right two levels, so 20 was lifted) |
| 40 | 20, 10, 30, null, null, null, 40 |
| 50 | 20, 10, 40, null, null, 30, 50 (node 30 leaned right two levels, so 40 was lifted) |
| 25 | 30, 20, 40, 10, 25, null, 50 (node 20 leaned right, its child 40 leaned left, so 30 was lifted twice) |

The final tree has 30 at the root, which is the answer.
