## Pattern

A graph's edges, and the question is whether they make one tree: every node joined, and no loop.

## Key insight

An edge closes a loop exactly when its two ends are already joined by earlier edges. So keep groups of joined nodes, each named by a root. With `n - 1` edges and no loop, every edge joins two groups, and the `n` groups end as one.

## Questions that lead there

1. Show `question`. What has to be true of these edges for them to make a tree?
2. How many edges does a tree on `n` nodes have? What goes wrong with one fewer, or one more?
3. Is the right count enough by itself? Try the second example: four edges, five nodes.
4. With the count right, how would you check that every node is joined, with no cleverness? Show `every-start`, then step through it.
5. Every search gave the same answer. What did all that work buy? How long does it take on 2,000 nodes?
6. Read the edges one at a time. When does a new edge close a loop?
7. How could you tell, fast, that two nodes are already joined? Show `join`, then step through it. What is a root, and how do you find one?
8. Each edge that joins two groups leaves one fewer. After `n - 1` of them, how many groups are left?
9. Show `loop`, then step through it. Why does the same root mean a loop?
10. On the last step of `loop`, the parent of node 1 changes. Why is that safe, and what does it save?

## Traps

- **Trusting the edge count.** A loop plus a cut-off node has the right count. Let them run `edge-count-trap`.
- **Only checking that every node is reached.** A loop can still reach every node. Let them run `connected-cycle-trap`.
- **Dropping the count check from union-find.** With too few edges, no edge closes a loop, yet the graph is in pieces. Let them run `two-isolated`.
- **Joining the two ends, not their roots.** Setting the parent of one end to the other end cuts that end away from its old group. Ask what happens to the nodes whose parents led to it.

## Prerequisites

- Walking a graph with a search, and lists of each node's neighbours.
- Following a chain of links to its end.
