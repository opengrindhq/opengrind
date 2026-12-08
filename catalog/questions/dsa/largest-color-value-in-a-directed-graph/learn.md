## Pattern

Work through the nodes in an order where every arrow points forward, and pass a running tally along each arrow.

## Key insight

The best tally at a node comes from the nodes pointing into it, plus the node's own color. In a good order every such node is finished before the node itself, so each tally is final when it is used. A loop shows up as nodes that never get their turn.

## Questions that lead there

1. Write the walk over every path out. What happens on a ring of three nodes?
2. How many paths can a graph with 100,000 arrows contain? Does listing them all make sense?
3. Which nodes can go first, with no arrow feeding into them?
4. If a node has two arrows coming in, what should it keep for each color?
5. How can you tell that some nodes never got their turn?
6. Once every node has had its turn, which number is the answer?

## Traps

- **Taking the longest path.** Ask whether the longest path is always the richest one. Let them run `longest-not-richest`.
- **Calling any revisit a loop.** Ask what it means when two routes meet at one node. Let them run `diamond`.
- **Missing a loop away from the start.** Ask whether a loop must contain the first node. Let them run `loop-after-tail`.
- **Arrows back to the same node.** Ask what a node pointing at itself means for the order. Let them run `self-loop`.

## Prerequisites

- Following arrows and recognizing loops.
- Counting with a small fixed alphabet.
- Thinking about the order in which work can be done in a graph.
