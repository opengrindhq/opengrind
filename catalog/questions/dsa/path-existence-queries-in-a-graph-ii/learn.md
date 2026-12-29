## Pattern

Binary lifting over greedy jumps. The farthest jump from each node is fixed and the queries are many, so prepare a few sizes of jump, then build each path from them.

## Key insight

A node further right never reaches less far, so the farthest jump is always safe. Find the largest number of farthest jumps that still stops before the target, trying the largest size first. One more jump reaches it.

## Questions that lead there

1. Show `question`. Which nodes does node 2 share an edge with? What should the query from 2 to 6 return?
2. How many edges can there be when all 100,000 values are close? Can we list them?
3. The values are sorted. Where are the nodes that one edge can reach from node 2? What do we need to remember about them?
4. Show `reach`, then step through it. Before each step, ask for the largest value the edge allows. What do you notice about the far row at the end?
5. From node 2 we could go to node 3 or node 4. Why is node 4 never the worse choice?
6. Show `walk`, then step through it. Which jumps did the third query repeat?
7. What does one walk cost on a chain of 100,000 nodes? And 100,000 of them?
8. We know where 1 jump lands from every node. How do we find where 2 jumps land? And 4?
9. Show `longer-jumps`, then step through it. Before each row, ask for the cell under node 0.
10. We don't know how many jumps a query needs. What is true of every count that stops before the target?
11. Show `stop-short`, then step through it. Before each step, ask whether to make the move.
12. A move lands exactly on the target. Why not take it?

## Traps

- **Taking a move that lands on the target.** Ask: "Could fewer jumps have landed there too?" Let them run `example-1`.
- **Trying the smallest size first.** Ask which sizes are left once 1 and 2 are used, if the count needed is 4. Let them run `example-1`.
- **Counting one edge from a node to itself.** Ask how many edges you cross if you never leave. Let them run `same-node`.
- **Forgetting that u can be the larger node.** Ask what the walk does when it starts to the right of its target. Let them run `backward-queries`.
- **Answering across a gap.** Ask where every jump from the last node before a gap lands. Let them run `no-edge`.
- **Stepping to the next node instead of the farthest one.** Ask whether one edge could have skipped a node. Let them run `farther-greedy`.

## Prerequisites

- Graphs, paths, and what the shortest path means when every edge counts as one.
- Moving two positions along a sorted list in one pass.
- Powers of two: every whole number is a sum of different ones.
