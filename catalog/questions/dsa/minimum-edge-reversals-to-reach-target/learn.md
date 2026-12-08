## Pattern

Shortest path where each step costs 0 or 1, found with a search that lets the free steps go first.

## Key insight

A walk along an edge is free, and walking it backwards costs one reversal. The edge count is the wrong measure. Let free steps jump the line, so each node is settled at its cheapest cost the first time it leaves the queue.

## Questions that lead there

1. If every edge could be walked for free, what would the answer be?
2. When does a walk along an edge cost something?
3. Is a route with fewer edges always cheaper?
4. What is the cheapest cost a single step can have, and the most expensive?
5. If you add a step of cost 0 to a node, where should it go in the line?
6. How do you know a node's cost is final?

## Traps

- **Counting edges.** Ask: does a free step count the same as a costly one? Let them run `chain-trap`.
- **Trusting the shortest route.** Ask whether a longer route can need fewer reversals. Let them run `fewest-edges-trap`.
- **Settling a node on first find.** Ask whether a free step could reach that node later. Let them run `fewest-edges-trap`.
- **Returning a sentinel.** A target with no edges should give -1. Let them run `target-has-no-edges`.

## Prerequisites

- Breadth-first search and queues.
- Shortest paths when every step costs the same.
