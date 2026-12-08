## Scan back for the parent

Read the walk into a list of (depth, value) pairs, in the order they were written. Then, for each node with depth d, look backwards through the earlier nodes for the nearest one with depth d - 1. That node is the parent. Attach the node to it as left child if the left slot is free, otherwise as right child.

This is correct because a walk visits nodes in preorder: the parent is always the nearest earlier node one level up. The scan can take up to n steps for each node, so the time is O(n²). With at most 1000 nodes that is about a million steps, which is fast enough, and the editorial does not call it too slow.

## Keep the path on a stack

The stack holds the path from the root to the latest node, with `path[d]` the latest node at depth d. For each new node of depth d, cut the stack back to length d. The top is then the node one level up, which is the parent. Attach the new node there, then push it.

Walkthrough on example 1: `8-3--1-6`.

| Read | Depth | Stack before | After cutting to depth | Parent | Attached as |
|---|---|---|---|---|---|
| 8 | 0 | empty | empty | none | root |
| 3 | 1 | 8 | 8 | 8 | left of 8 |
| 1 | 2 | 8, 3 | 8, 3 | 3 | left of 3 |
| 6 | 1 | 8, 3, 1 | 8 | 8 | right of 8 |

The tree is 8 with children 3 and 6, and 1 under 3. Level order: 8, 3, 6, 1.

Each node is pushed and popped at most once, so the time is O(L), where L is the length of the string, and the space is O(n) for the stack.
