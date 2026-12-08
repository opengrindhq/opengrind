## Pattern

Choose one option per row, where each choice is forbidden from matching the one before, and minimise the total.

## Key insight

Each house only cares about the house before it. So the search can carry a single row of totals forward. For each house, the best total for a color is its cost plus the cheapest total from a different color, and only the two cheapest totals of the row before are needed.

## Questions that lead there

1. How many ways are there to paint 100 houses in 20 colors?
2. Does the choice for one house affect the houses further along, or only its neighbour?
3. For a given house, which previous totals could it use?
4. If the cheapest previous total has the same color, which total is the next best?
5. What does one row of totals need to remember, and what can be thrown away?

## Traps

- **Taking the cheapest now.** Ask what that choice forces on the next house. Let them run `greedy-trap`.
- **Repeating the same color.** Ask which colors are forbidden for a house. Let them run `same-color-trap`.
- **One house.** With no neighbour, the answer is the cheapest cost in the row. Let them run `one-house`.

## Prerequisites

- Dynamic programming over a sequence, with one row of state.
- Finding the smallest and second smallest of a list in one pass.
