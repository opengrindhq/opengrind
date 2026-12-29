## Pattern

Two-colouring a tree with one breadth-first walk, so that "an even number of steps apart" becomes "in the same group".

## Key insight

Every edge switches the group, so nodes an even number of steps apart share one. The new edge is one more switch: node i counts its own group in the first tree, and the group its partner is not in. Pick the partner in the smaller group, and the larger group counts.

## Questions that lead there

1. Show `question`. Which nodes of its own tree does node 0 count? Does it count itself?
2. How would you find the targets of every node with no cleverness at all? Show `own-tree`, then step through it.
3. Look down the finished table. How many different lists are there? Who shares a list?
4. Join node i to a node of the second tree. How far is that node from i? How far are its neighbours?
5. Show `other-tree`, then step through it. Which partner is best, and why?
6. Did the best partner depend on i?
7. How many visits is all this walking for 100,000 nodes in each tree?
8. Nodes 0 and 1 are joined by an edge. Can any node be an even number of steps from both? So what does one edge tell you?
9. Show `two-groups`, then step through the first tree. Which nodes had a choice of group? Then finish the second tree.
10. Node i is in one group of its tree. Which group of the second tree does it count, and how do you make that the larger one?
11. Show `answers`, then step through it. How much work is each answer now?

## Traps

- **Always joining node 0 of the second tree.** Ask: "Which nodes come in when you join node 0? And when you join its neighbour?" Let them run `trap-star-in-second`.
- **Giving every node the larger group of its own tree too.** Node i can choose its partner, but not its own group. Let them run `star-and-small-star`.
- **Leaving node i out of its own count.** Ask how many steps node i is from itself. Let them run `two-single-edges`.
- **Walking from every node.** It gives the right answers, but too slowly. Let them run `random-pair-largest`.

## Prerequisites

- Breadth-first search with a queue.
- Neighbour lists built from a list of edges.
- Even and odd numbers: adding one switches between them.
