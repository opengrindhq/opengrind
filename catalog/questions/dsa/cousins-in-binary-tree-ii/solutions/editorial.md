## Scan the level for each node

Two nodes are cousins when they are on the same level and have different parents. So a node's cousins' total is the total of its level, minus the total of its parent's children (which includes the node itself).

A simple way to do this: record each node's depth and parent. For each node, scan every node on the same depth, and add the original values of those with a different parent. Store the results, and only then write them into the tree.

This is correct, but each node scans the whole tree. That is O(n²) time for up to 100,000 nodes, far too slow.

## Walk level by level

Do the same sum once per level instead. The root's new value is 0. For each level, read every node's children and their total, and the total of the whole next level. Read all of these before changing any value, so every number is an original one. Then give each child the next level's total minus its group's total, and move down.

Each node is visited once and each child is read once, so this is O(n) time. The extra space is the list of nodes on one level, which is O(n) in the worst case.

Walk through `[4, 1, 6, 2, null, null, 5]`. The level below the root holds 1 and 6, with total 7, and together they are one sibling group with total 7. So 1 and 6 each get 7 - 7 = 0. Now node 1 has one child, 2, and node 6 has one child, 5. The level below holds 2 and 5, with total 7. So 2 gets 7 - 2 = 5, and 5 gets 7 - 5 = 2.
