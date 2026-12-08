## Pattern

Two searches in a row: one from every burning cell at once to get fire times, then one from the person that respects those times.

## Key insight

The fire's timing does not depend on the person, so it can be worked out first. The person then only needs to arrive strictly before each cell burns, and the first time a cell is reached is the earliest it can be reached.

## Questions that lead there

1. Which cells does the fire reach first? How would you measure how long it takes?
2. If you know each cell's fire time, what must be true for the person to step onto it?
3. Does waiting ever help the person? What happens to the fire while they wait?
4. If you searched from one burning cell only, would you miss any? How could you start from all of them together?
5. When the first escape cell comes off the queue, why can't a later one be faster?

## Traps

- **Ignoring the spread.** Ask whether the fire stays where it started. Let them run `ignored-fire-trap`.
- **Stepping in as it lights.** Ask what a cell burning at second d means for arriving at second d. Let them run `burn-at-arrival`.
- **Counting corners.** Ask which edge cells the statement leaves out. Let them run `all-corners`.

## Prerequisites

- Breadth-first search on a grid.
- Shortest paths on an unweighted grid.
