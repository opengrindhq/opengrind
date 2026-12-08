## Pattern

Explore a graph outward from one start node, and skip the nodes that are not allowed. Count what the exploration visits.

## Key insight

A node is reachable exactly when some walk from the start reaches it without touching a blocked node. A single outward exploration that never enters a blocked node finds all of them, and touches each node once.

## Questions that lead there

1. What makes a node reachable from node 0 when some nodes are blocked?
2. In a tree, how many paths lead from node 0 to a given node?
3. If you explore outward from node 0, what do you do when you reach a blocked node?
4. Should a blocked node be counted? Should a walk pass through it?
5. What would go wrong if you visited the same node twice?
6. How many steps does one exploration take in total, compared with checking every node's path separately?

## Traps

- **Counting a blocked node.** Ask: "Can you reach a node that you are not allowed to step on?" Let them run `blocked-leaf`.
- **Reading each edge in one direction.** Ask: "Can you walk an edge from either end?" Let them run `reversed-edges`.
- **Walking through a blocked node.** Ask: "Once a walk is stopped at a blocked node, can anything beyond it still be reached?" Let them run `chain-through`.

## Prerequisites

- Adjacency lists for an undirected graph.
- A stack or a queue used to explore outward, and a way to mark nodes as seen.
