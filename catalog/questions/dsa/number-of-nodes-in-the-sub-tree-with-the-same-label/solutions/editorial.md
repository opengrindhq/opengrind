## Search each subtree on its own

Root the tree at node 0 and record each node's parent. For every node, walk down through its descendants, never back up through the parent, and count the nodes whose letter matches. This is clearly correct, since it counts exactly the subtree's nodes.

The cost is the problem. Every node is visited once for each ancestor it has, so the total work is the sum of all subtree sizes. On a path of 100,000 nodes that sum is about 5 billion steps, far too many. The search is only fast when the tree is shallow.

## Fold letter counts up the tree once

Root the tree at node 0 and list the nodes so each one appears before its children. A simple walk from the root does this. Then go through the list backwards. By the time a node is reached, all of its children have already added their counts to it. The node adds its own letter, its answer is the count of its own letter, and it passes its full counts up to its parent.

Each node keeps 26 counts, one per letter. Adding a child's counts takes 26 steps, and each node is added to its parent once, so the total time is O(26 · n) and the space is O(26 · n).

Walkthrough on the first example, `n = 4`, edges `[0, 2], [2, 1], [2, 3]`, and labels `xyxz`. Rooted at 0, node 2 has children 1 and 3.

- Node 1 is a y. Its counts are y: 1, so its answer is 1. It passes that up to node 2.
- Node 3 is a z. Its answer is 1. It passes that up to node 2.
- Node 2 is an x. Its children add y: 1 and z: 1, and its own x makes x: 1. Its answer is 1. It passes x: 1, y: 1, z: 1 up to node 0.
- Node 0 is an x. It adds its own x to the counts from node 2, so x: 2. Its answer is 2.

The answer is `[2, 1, 1, 1]`.
