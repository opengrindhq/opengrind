## Read the groups in level order

The list is the tree written out level by level. The first number is the root. After it come the groups, one per node, in the same level order. Each group lists a node's children in their given order, followed by -1.

Create one binary node for each label as you meet it. Then walk the groups in order. For a parent with children c1, c2, ..., ck, set the parent's left pointer to c1, and set each ci's right pointer to c(i+1). A node with no children has an empty group, so it gets no left pointer. The last child gets no right pointer.

Take example-1, the list 2 5 1 -1 3 4 -1 6 -1 -1 -1 -1. The parents come in the order 2, 5, 1, 3, 4, 6.

| Parent | Group | Links made |
|---|---|---|
| 2 | 5 1 | left of 2 is 5; right of 5 is 1 |
| 5 | 3 4 | left of 5 is 3; right of 3 is 4 |
| 1 | 6 | left of 1 is 6 |
| 3, 4, 6 | empty | none |

The root is 2, so the binary tree in level order is [2, 5, null, 3, 1, null, 4, 6].

Each number in the list is read once, and each label gets one node. So the time is O(N), and the map from label to node takes O(N) space. The list itself holds 2N numbers.
