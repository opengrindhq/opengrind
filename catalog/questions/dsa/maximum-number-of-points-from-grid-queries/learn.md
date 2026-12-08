## Pattern

Growing one region from a corner as a threshold rises, with the queries handled in order of their thresholds.

## Key insight

A walk for a higher query can use every cell a lower query could use, so the reachable region only grows. If the walk always takes its cheapest edge cell first, each cell is looked at once in total.

## Questions that lead there

1. Write the walk for one query. What decides whether the walk may stand on a cell?
2. Run the walk again for a higher query. What changes, and what stays the same?
3. Could you keep the walk from the lower query and extend it instead? What would you need to know about its edge?
4. Which edge cell should be taken first, and how would you find it quickly?
5. How many times is each cell looked at in total?

## Traps

- **Counting every low cell.** Ask: "Can the walk actually get there?" Let them run `sealed-corner`.
- **Letting the walk onto an equal cell.** Ask what the rule says about a cell equal to the query. Let them run `equal-walls`.
- **Walking only right and down.** Ask which directions the walk may take. Let them run `hook-up`.
- **Forgetting the top-left cell.** When it is not below the query, the answer is 0. Let them run `no-start`.

## Prerequisites

- Breadth-first search on a grid.
- Min-heaps, and what the smallest item gives you at once.
- Sorting items while keeping track of where each one came from.
