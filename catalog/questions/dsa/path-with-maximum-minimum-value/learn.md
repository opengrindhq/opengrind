## Pattern

Ask a yes or no question about a guessed score, then search over the scores.

## Key insight

Lowering the bar never removes a route. So if a score works, every lower score works too, and the best score is the highest one that still works.

## Questions that lead there

1. What is the simplest idea? Try every route and keep the best lowest value. How many routes are there?
2. Pick a score. Which cells can a route use if every cell on it must be at least that high?
3. If a route reaches the bottom-right corner for one score, does it reach it for a lower score?
4. So how could you find the highest working score without testing every route?

## Traps

- **Walking only right and down.** Ask: "Could the best route turn back up or left?" Let them run `needs-backtrack`.
- **Following the biggest neighbour.** Ask: "Does the largest next cell always lead to the best route?" Let them run `greedy-walk-trap`.
- **Forgetting the start cell.** Ask: "Does the score count the cell you start on?" Let them run `single-cell`.

## Prerequisites

- Grid traversal with a queue.
- Searching over a sorted list of values.
