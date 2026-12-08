## Pattern

A shortest-path search where the nodes are the places a moving object can stop, and each edge costs the distance it rolls.

## Key insight

The cost of a route is the number of cells rolled over, not the number of rolls. A priority queue on that cost finds the shortest route to each resting place, and the first time the destination comes out of the queue its cost is final.

## Questions that lead there

1. If one roll covers five cells and another roll covers one, which one moves the ball further?
2. What does the question count: rolls or cells?
3. If a resting place can be reached two ways, which way should you remember?
4. In what order should unfinished resting places be taken so that the first answer is the cheapest?
5. When can you stop searching?

## Traps

- **Counting rolls.** Ask what a long roll costs compared with a short one. Let them run `far-end`.
- **Stopping at the destination on a pass.** Ask whether the ball stops there. Let them run `rolls-past`.

## Prerequisites

- Shortest paths with non-negative weights, and a priority queue.
- A grid as a graph, with a rule for each neighbour.
