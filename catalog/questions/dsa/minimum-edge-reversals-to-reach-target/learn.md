## Pattern

0-1 BFS: the cheapest walk when every step costs 0 or 1, using a double-ended queue.

## Key insight

A step along an edge is free, and a step against it costs one reversal. Take off the cheapest waiting node, at cost d. A free step gives cost d, so that node joins the front. A reversing step gives d + 1, so that node joins the back. The queue stays in order of cost, so a node's cost is final the first time it is taken off.

## Questions that lead there

1. Show `question`. Follow the edges from the start. Where are you stopped, and what would let you go on?
2. How many sets of edges could we reverse, if we tried them all?
3. What does a step along an edge cost? And a step against it? Show `step-cost`, then step through it.
4. Does the walk with the fewest edges always need the fewest reversals?
5. Suppose we take nodes from a plain queue, and fix each cost when the node is found. Show `plain-queue`, then step through it. Which node comes off too early?
6. In what order should nodes come off, so that each cost is already final?
7. The cheapest waiting node costs d. What cost does a free step from it give? And a reversing step?
8. So where in the queue can each new node join, with no sorting? Show `free-first`, then step through it.
9. Take the edges 0 to 1, 1 to 2 and 2 to 0, and walk from 0 to 2. What cost does node 2 get first, and what does it end with?

## Traps

- **Counting edges, not reversals.** Ask: "What does a step along an edge cost?" Let them run `chain-trap`.
- **Trusting the shortest walk.** Ask: "Can a longer walk need fewer reversals?" Let them run `fewest-edges-trap`.
- **Fixing a cost in a plain queue when a node is first found.** Ask: "Was the node at the front the cheapest one waiting?" Let them run `fewest-edges-trap`.
- **Following only the edges that point the right way.** Ask: "What if every edge points back at you?" Let them run `two-node-back`.
- **Returning the large starting cost.** A target that is never found should give -1. Let them run `target-has-no-edges`.

## Prerequisites

- Breadth-first search with a queue.
- A directed graph kept as a list of edges for each node.
- A double-ended queue: adding and removing at both ends takes constant time.
