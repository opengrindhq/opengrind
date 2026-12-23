## Pattern

Two-colouring with breadth-first search: colour one node, let each link force the next colour, and stop at a link whose ends match.

## Key insight

Once one node has a group, its links force every other group in its piece. So there is nothing to guess, and one link inside a group proves that no split works.

## Questions that lead there

1. Show `question`. What does each link say about its two ends?
2. How would you find a split with no cleverness at all? Show `every-split`, then step through it.
3. How many splits do 100 nodes have?
4. Put node 0 in group 0. Which group must each of its neighbours be in? And their neighbours?
5. So how many real choices were there? Show `walk`, and step through the first two links.
6. Node 1 can be reached from node 2 and from node 3. What has to be true when the second path gets there? Step on to that link.
7. The queue is empty, but two nodes have no group. What now? Step to the second piece.
8. What if two paths disagree about a node? Show `clash`, then step to the red link.
9. Would starting with the other group have saved it?
10. How many times is each link checked?

## Traps

- **Looking at one piece only.** Ask: "What does a walk from node 0 see if node 0 has no links?" Let them run `far-triangle`.
- **Using the numbers.** Ask: "Nodes 0 and 2 are both even. Can a link join them?" Let them run `numbering-trap`.
- **Skipping nodes that already have a colour.** Ask: "Which link closes the triangle, and when is it checked?" Let them run `example-2`.

## Prerequisites

- Breadth-first search with a queue.
- Adjacency lists for a graph.
