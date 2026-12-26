## Pattern

Answer the queries from lowest to highest with one walk that keeps growing. Keep the walk's edge in a min-heap, and collect its lowest cell first.

## Key insight

A walk for a higher query may stand on every cell a lower query's walk stood on, so the walk only gains cells. The edge is the cells beside the walk that aren't collected yet. Any way out of the walk crosses it. When the lowest edge cell is not below the query, no other edge cell is either, so the walk is complete.

## Questions that lead there

1. Show `question`. Which blue cells can the walk collect, starting from the top left?
2. How would you find every cell one query can collect?
3. Now do it for every query. Show `walk-again`, then step through it. Which cells did we collect again?
4. If a cell was collected for query 5, can query 10 use it too? Do we have to start over?
5. Which queries should come first, so the walk never has to give a cell back?
6. The walk is growing. Which cells could it step to next, and which one should it try first?
7. Show `grow-one-walk`, then step through it. When the lowest edge cell is not below the query, how do you know nothing is missed?
8. The queries may come in any order. How do you put each answer in its own place?
9. Could the walk save work by only going right and down? Show `right-and-down`, then step through it.

## Traps

- **Counting every low cell.** Ask whether the walk can get to each one. Let them run `sealed-corner`.
- **Standing on a cell equal to the query.** Ask what the rule says about equal values. Let them run `equal-walls`.
- **Walking only right and down.** Ask which ways a step may go. Let them run `hook-up`, then step through question 9's picture.
- **Collecting the top-left cell without a check.** Ask what a query earns when that cell is not below it. Let them run `no-start`.
- **Returning the answers lowest query first.** Ask which query each answer belongs to. Let them run `example-3`.

## Prerequisites

- Breadth-first search on a grid, with bounds checks and seen marks.
- A min-heap, which always has its smallest item in front.
- Sorting positions by the values they point to.
