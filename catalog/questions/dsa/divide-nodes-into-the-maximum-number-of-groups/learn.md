## Pattern

Breadth-first search from every node: each ring of nodes at one distance is a group, and each piece keeps its best count.

## Key insight

One edge changes the group number by exactly 1. So with the start in group 1, a node `d` edges away can be at most in group `d + 1`. Giving every node that highest group is itself a split that works, unless an edge joins two nodes in the same ring.

## Questions that lead there

1. Show `question`. What does an edge say about the groups of its two ends? What does it leave open?
2. Suppose we tried every group for every node. How many splits is that for 10 nodes?
3. Put one node in group 1. How high can its neighbours go? And a node 2 edges away? Show `best-split`, then step through it.
4. Is giving every node its highest group a split that works?
5. Which node should be the start? Show `one-start`, and step to the end.
6. What does a search from node 1 say about nodes 4 and 5, in another piece? Show `every-start`, then step through it.
7. Why can the best counts of two pieces simply be added?
8. What if an edge joins two nodes in the same ring? Show `clash`, then step to the red edge.
9. Would another start have saved it?
10. How many searches are there, and what does each one cost?

## Traps

- **Starting from one node per piece.** Ask: "Node 1 is joined to nodes 2 and 3. What does a search from node 1 give, and one from node 2?" Let them run `smallest-start-trap`.
- **Ignoring an edge inside a ring.** Ask: "In a triangle, which groups do the three nodes get? Is every edge fine?" Let them run `odd-cycle-trap`.
- **Checking only the first piece for a bad edge.** Ask: "The first piece is fine and a later one holds a triangle. What do you return?" Let them run `odd-loop-in-later-piece`.

## Prerequisites

- Breadth-first search with a queue.
- Neighbour lists for a graph.
- Connected pieces of a graph.
