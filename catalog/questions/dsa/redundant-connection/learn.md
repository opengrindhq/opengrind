## Pattern

Add edges one at a time and keep track of which nodes are already connected. The first edge that joins two nodes already connected is the one that closes the loop.

## Key insight

An edge that joins two nodes already linked by earlier edges closes a loop. In a graph with exactly one loop, that edge lies on the loop, so removing it leaves a tree. Because edges arrive in input order, the edge that closes the loop is the last edge of the loop to arrive, which is the one the question asks for.

## Questions that lead there

1. Add the edges one at a time. When does an edge stop giving new information?
2. How would you check quickly whether two nodes are already linked?
3. When you join two groups, what has to change, and how would you find which group a node is in?
4. Which edge of the loop closes it in input order? Is it the first edge on the loop, or the last?
5. Why can't the loop close before its last edge arrives?
6. How could you check that a node belongs to a group without searching the whole graph?

## Traps

- **Returning the last edge.** Ask: "Is the last edge always on the loop?" Let them run `last-edge-trap`.
- **Checking only whether both ends were seen before.** Ask whether the two ends must be linked, or only seen. Let them run `seen-trap`.
- **Checking only for a direct edge.** Ask whether two nodes must be neighbours to be connected. Let them run `pentagon`.

## Prerequisites

- Graphs as lists of edges, and what a loop is.
- Following parent links up to a root, which is the idea behind groups.
