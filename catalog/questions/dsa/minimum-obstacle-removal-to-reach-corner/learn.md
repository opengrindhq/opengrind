## Pattern

A shortest-path search on a grid where each step costs either 0 or 1.

## Key insight

Only two costs exist, so a double-ended queue keeps the cells in cost order. Free steps go to the front, paid steps go to the back, and a cell is updated whenever a cheaper route reaches it.

## Questions that lead there

1. If every step cost one, how would you find the shortest route through a grid?
2. Which steps in this grid cost nothing, and which cost one?
3. Can a cell reached through a wall ever be worth more than one reached over open ground?
4. What should you do with a cell when you find a cheaper way to it?
5. Should a free step wait in the same line as a paid step?

## Traps

- **Fewest steps.** Ask: "Does the shortest route always cross the fewest walls?" Let them run `fewest-steps-trap`.
- **First visit wins.** Ask: "What if a cell is reached again by a cheaper route?" Let them run `first-visit-trap`.

## Prerequisites

- Breadth-first search on a grid.
- Shortest paths with weights, at least informally.
