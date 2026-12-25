## Pattern

Tree diameter with two breadth-first searches: the first finds an end of a longest path, the second measures from it.

## Key insight

The farthest node from any start is an end of a longest path. So walk once to find that node, then walk again from it. The largest distance in the second walk is the diameter.

## Questions that lead there

1. Show `question`. Which path is the longest here, and how many edges does it have?
2. If you knew one end of a longest path, how would you find its length?
3. You don't know an end. What could you do with no cleverness at all? Show `every-start`, then step through it.
4. Which rows reach the most, and what is special about their start nodes?
5. What does that cost for 10,000 nodes?
6. The walk from node 0 fell short. Where is node 0 on the longest path?
7. Show `swap` up to the longest path. It doesn't end at far. How long is each half of it, cut at node 0?
8. How far is far from node 0? Could you swap it in for one half? Now show the swap.
9. So what does one walk from any node give you, and what would you do next? Show `two-walks`, then step through it.
10. What if the start is off to one side of the longest path? Cut the path at its node nearest to the start and argue again.

## Traps

- **Stopping after one walk.** Ask: "Does the longest path have to start at node 0?" Let them run `one-sweep-trap`.
- **Adding the two deepest branches at node 0.** Ask whether the longest path must touch node 0. Let them run `root-branch-trap`.
- **Keeping the old distances for the second walk.** Every node then looks visited already. Let them run `path-shuffled`.
- **Counting nodes instead of edges.** Ask how many edges a single node has. Let them run `one-node`.

## Prerequisites

- Trees as lists of neighbours.
- Breadth-first search, which reaches the nearest nodes first.
