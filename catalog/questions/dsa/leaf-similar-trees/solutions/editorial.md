## Collect the leaves of each tree

Two trees match when they have the same leaves in the same order. Inner nodes do not matter. So ignore them and build a list of leaf values for each tree.

Walk a tree with a stack. Pop a node. If it has no children, it is a leaf, so add its value to the list. Otherwise push its children, right child first, so the left child is popped next. Doing it this way means the leaves come out from left to right.

When both lists are built, compare them. They must have the same length and the same values in the same order.

Take the first tree `4, 2, 6, 1, 3`. Its leaves from left to right are 1, 3 and 6. Take the second tree `4, 2, 6, 3, 1`. Its leaves are 3, 1 and 6.

| Step | First tree's leaves | Second tree's leaves |
|---|---|---|
| Start | none | none |
| Leaf found | 1 | 3 |
| Leaf found | 1, 3 | 3, 1 |
| Leaf found | 1, 3, 6 | 3, 1, 6 |

The lists differ at the first position, 1 against 3, so the answer is false.

Each node is visited once and does constant work, so the time is O(n1 + n2) for the two trees. The lists hold the leaves, and the stack holds at most a tree's height, so the space is O(n1 + n2) in the worst case.
