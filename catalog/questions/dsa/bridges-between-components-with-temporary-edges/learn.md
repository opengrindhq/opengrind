## Pattern

Shrink every group of nodes that stays together without a bridge into one node. What is left is a tree of bridges, and each query becomes a question about two paths in that tree.

## Key insight

A temporary edge stops exactly the bridges between its two ends from being bridges. So the answer is the number of bridges from C to D, less the ones that also lie between A and B. The size of that overlap comes from distances alone: pair the four ends the other way, and the total drops by two for each shared bridge.

## Questions that lead there

1. Show `question`. Before any edge is added, which edges are bridges here?
2. Take the first query. Show `new-cycle` with only the added edge. Which edges now have another way round?
3. Add the new cycle, then the bridges left. Could an edge away from that cycle have changed?
4. Two different paths from C to D go through the triangle. Can one of them cross more bridges than the other?
5. How would you answer one query with no cleverness at all? What does that cost for 10,000 queries?
6. What stays the same between queries, so that you need to work it out only once?
7. Show `groups`, then step through it. Before each step, ask whether the node joins the group above it or starts its own.
8. Shrink each group into one node. Why can't the lines that are left make a cycle?
9. Show `group-tree`, then step through it. Before each step, ask which lines the added edge closes and which ones still count.
10. What does one query cost when the tree is a line of 10,000 nodes?
11. Do you need to know which bridges are shared, or only how many?
12. Show `overlap` with the two paths only. Now pair the four ends another way. Which line does neither new path use? Add the swapped ends.
13. You don't know which pairing skips the shared part. What can you do about that?
14. How do you get the distance between two nodes of a tree without walking it?

## Traps

- **Ignoring the added edge.** Ask what it does to the edges between its own ends. Let them run `ignores-new-edge-trap`.
- **Subtracting all the bridges between A and B.** Ask whether every one of them was on the way from C to D. Let them run `star-leaves`.
- **Trying only one way to pair the ends.** Ask whether A is always on C's side of the shared part. Let them run `example-4`.
- **Testing for a bridge with >= instead of >.** Ask what an equal low says about the cycle. Let them run `ring-of-four`.
- **Skipping every edge to the node you came from, when the added edge is in the graph.** Ask what happens when A and B already have an edge. Let them run `example-2` with the direct approach.

## Prerequisites

- Finding the bridges of a graph with one depth-first walk.
- Depth in a rooted tree, and the lowest common ancestor of two nodes.
- Jumping up a tree in steps of 1, 2, 4, 8 and so on.
