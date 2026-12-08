## Record, total, then write

Each node's new value is the sum of its children's original values. So a total must be worked out while the children still hold their starting values. Writing a value too early can spoil the total of its parent.

The approach uses four passes. First, walk the tree with a stack and list every node. Second, work out each node's total from its children and keep the totals in a separate list. Nothing has been written yet, so every child still has its original value. Third, write the totals into the nodes. Last, walk the tree again in preorder, with a stack, collecting the values.

Walkthrough on the level-order list 1, 2, 3, 4, 5, which is the root 1 with children 2 and 3, and 2 with children 4 and 5. The totals are 5 for the root (2 + 3), 9 for the node holding 2 (4 + 5), and 0 for the leaves 3, 4 and 5. The updated tree has root 5, children 9 and 0, and the node 9 has children 0 and 0. Preorder gives 5, 9, 0, 0, 0.

Complexity: each node is visited a constant number of times, so time is O(n). The node list and the stack hold up to n entries, so space is O(n).

A recursive version is shorter, but it can exceed the call stack on a 10,000-node chain, which is why this version uses explicit stacks.
