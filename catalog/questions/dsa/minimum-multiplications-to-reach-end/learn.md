## Pattern

Shortest path in an implicit graph: each value is a node, each multiplier is an edge, and the fewest steps is the shortest distance.

## Key insight

Every step costs the same, so the first time a value is reached is the fewest steps to reach it. Each value needs to be expanded only once, and the search can stop as soon as the end value is reached.

## Questions that lead there

1. If each step is a move, what is the graph? What are its nodes and its edges?
2. How many values are there in total, and what does that say about how much memory you need?
3. Two routes reach the same value. Which one do you keep, and why?
4. In what order should the values be visited so the first arrival is the fewest steps?
5. What does the modulus do to a product, and where does the search need it?

## Traps

- **Taking the wrong remainder.** Ask what 11 times 9001 gives, and what the statement says to keep. Let them run `wrap-around`.
- **Counting a step when none is needed.** Ask what the answer is when the start already equals the end. Let them run `same-start-end`.
- **Searching a value that can never be reached.** Ask what happens when every multiplier is even and the start is odd. Let them run `parity-lock`.

## Prerequisites

- Breadth-first search and a queue.
- The idea of shortest paths in an unweighted graph.
- Modular arithmetic, and why a remainder keeps values in a fixed range.
