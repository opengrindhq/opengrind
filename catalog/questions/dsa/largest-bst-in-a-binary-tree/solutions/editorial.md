## Check every subtree on its own

A subtree is a search tree exactly when its in-order walk, which is left, node, right, gives strictly increasing values. So walk each node's subtree, check the order, and if it passes, count its nodes. Keep the largest count.

Each node's subtree can be as large as the tree, so on a skewed tree this does about n walks of up to n steps: O(n^2) time, O(n) space.

## Pass each subtree's smallest and largest value up

Process the children before their parent. For every subtree, record three things: whether it is a search tree, its size, and its smallest and largest values. A node's subtree is a search tree when both children are, and its value is greater than the left child's largest value and less than the right child's smallest value. An empty side has no values, so it never blocks the check. When the check passes, the size is the two child sizes plus one, and the bounds extend to include the node.

On the example `[10, 5, 15, 1, 8, null, 7]`, working up from the leaves:

| Node | Valid | Size | Smallest | Largest |
|---|---|---|---|---|
| 1 | yes | 1 | 1 | 1 |
| 8 | yes | 1 | 8 | 8 |
| 5 | yes, 1 < 5 < 8 | 3 | 1 | 8 |
| 7 | yes | 1 | 7 | 7 |
| 15 | no, 7 is not above 15 | - | - | - |
| 10 | no, its right child is not valid | - | - | - |

The largest valid size is 3. Each node is handled once, so this takes O(n) time and O(n) space.
