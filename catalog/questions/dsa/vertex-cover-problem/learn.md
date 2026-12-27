## Pattern

Branching search: at each node there are two cases, so solve both smaller graphs and keep the better total.

## Key insight

If a node is left out of the cover, all of its neighbours must be in it. And a node with one uncovered edge needs no choice, because its neighbour is never a worse pick.

## Questions that lead there

1. Show `question`. What does one edge ask of the cover?
2. How would you find the answer with no cleverness at all? How many sets is that for 24 nodes?
3. Which node would you like to take first? Show `busiest-first`, then step through it.
4. The best cover leaves node 1 out. What had to be true of nodes 2, 4 and 6 then?
5. Show `in-or-out`. Is there a third case for node 1?
6. What question is left on the graph after each case?
7. A node has one uncovered edge. Which end would you take, and could that ever cost you? Show `one-edge-left`, then step through it.
8. Now put both rules together. Show `both-ways`, then step through it. Where do the two totals meet?
9. How many nodes does each case remove, at the least? What does that say about the number of calls?

## Traps

- **Always taking the busiest node.** Ask: "How many nodes do the edges left over still need?" Let them run `spider-trap`.
- **Counting one node when all the neighbours are taken.** Ask how many nodes the cover gained when the node was left out. Let them run `triangle`.
- **Taking the node with one edge, not its neighbour.** Ask which of the two could cover more. Let them run `star-of-ten`.
- **Trying only the case that leaves the busiest node out.** Ask what its neighbours cost, compared with one node. Let them run `bowtie`.

## Prerequisites

- Recursion, and combining what two calls return.
- Neighbours in an undirected graph.
- Bit masks: a set of nodes as the bits of one number.
