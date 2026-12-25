## Pattern

Minimum spanning tree: take edges from cheapest to dearest, and skip any edge that would close a loop.

## Key insight

The cheapest edge that joins two groups is always safe to keep. Any spanning tree without it can swap an edge for it and weigh no more.

## Questions that lead there

1. Show `question`. How many edges does it take to connect all six nodes, with none to spare?
2. Which edges would you like to keep? Show `cheapest-only`, then step through it up to the edge of weight 4.
3. What did that edge connect that wasn't connected before? Step to the end. Which nodes are cut off?
4. So when is a light edge useless? If each node starts as its own group, what does a useful edge do to the groups?
5. Could keeping the cheapest join now cost you more later? Show `swap` up to the full spanning tree, and ask what happens when the cheapest join is added.
6. Which edge can go once there is a loop? Now show the edge to drop.
7. If an edge is useless now, can it become useful later? So what order lets you read each edge once?
8. How can you tell quickly that two nodes are in one group? Show `cheapest-first`, then step through it.
9. At the edge of weight 6, why does the parent of node 2 change, when the edge joins nodes 1 and 3?
10. Which part of the work is slowest?

## Traps

- **Adding up the cheapest edges.** Ask: "Can three cheap edges that go round a triangle all be kept?" Let them run `cheap-triangle`.
- **Settling for any spanning tree.** Ask: "Does your walk look at the weights when it picks an edge?" Let them run `heavy-first-edge`.
- **Joining the nodes and not their roots.** Ask: "If you change the parent of a node that isn't a root, who gets left behind?" Let them run `star-with-extra`.

## Prerequisites

- Sorting a list by a key.
- Graphs as lists of edges.
- Union-find helps, but the lesson builds it from groups and their roots.
