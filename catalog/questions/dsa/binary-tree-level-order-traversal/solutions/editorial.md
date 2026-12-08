## Walk the whole tree once per depth

Ask for depth 0 first, then depth 1, and so on. For each depth, walk the entire tree, collecting the values at that depth in left-to-right order. Stop at the first depth that has no nodes.

This is correct, and each walk takes O(n) time. There is one walk per depth, so the total is O(n × h), where `h` is the height. On a deep tree that is many walks over many nodes, so it is only a first step.

## Build each depth from the one before

Keep the current depth as a list of nodes, in left-to-right order. Record their values as one group. Then go through the list once, and collect each node's left child and then its right child, into a new list. That new list is the next depth, and it is still in left-to-right order because the nodes were.

Repeat until the list is empty. Each node is visited once: O(n) time. The list holds at most one depth at a time, so the extra space is O(w), where `w` is the widest depth.

Walk through the tree `[8, 2, 9, null, 5, null, 1]`:

| Depth list | Values recorded | Next depth built from it |
|---|---|---|
| 8 | [8] | 2, 9 |
| 2, 9 | [2, 9] | 5 (the children of 2 are null, 5), then 1 (the children of 9 are null, 1) |
| 5, 1 | [5, 1] | none |

The groups are [8], [2, 9] and [5, 1].
