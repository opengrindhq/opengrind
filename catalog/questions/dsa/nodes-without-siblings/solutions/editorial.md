## Scan all parents

For each node, search the whole tree for its parent. Once you find the parent, check whether both of its child slots are filled. If one is empty, the node has no sibling. The root is skipped, since it counts as having a sibling. This is correct, but every search scans the whole tree, so the work is O(n^2) time. The list of nodes takes O(n) space.

## Check each node's children

A node's sibling is always one of its parent's two children. So you never need to search for a parent. Visit every node once. Look at its two child slots. If one is filled and the other is empty, report the filled child, because it has no sibling. A node with two children reports nothing. The root is never a child, so it is never reported. This takes O(n) time, and the stack holds at most O(n) nodes.

On the tree 10 with children 4 and 6, where 4 has an empty left slot and 9 on the right, 6 has 12 on the left and an empty right slot, and 9 has 2 on the left:

- At 10: both slots are filled, so nothing is reported.
- At 6: the right slot is empty, so 12 is reported.
- At 4: the left slot is empty, so 9 is reported.
- At 9: the right slot is empty, so 2 is reported.

The answer is 12, 9 and 2, in any order. Nodes 4 and 6 are never reported, because each has a sibling.
