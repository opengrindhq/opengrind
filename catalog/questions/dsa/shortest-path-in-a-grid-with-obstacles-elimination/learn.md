## Pattern

Breadth-first search where a state is more than a position: here, the cell and the number of removals used to reach it.

## Key insight

Two routes can reach the same cell with different numbers of removals used, and only one of them may be able to finish. So visit each pair of cell and removals used once, not each cell once. The count never needs to go above `m + n - 3`, because that many removals pay for a route that only goes down and right.

## Questions that lead there

1. Show `question`. Which cell uses the removal, and does stepping onto it count as a step?
2. With no removals at all, how would you find the fewest steps?
3. Now add a count of removals and still visit each cell once. Show `one-visit`, then step through it.
4. Two routes reached the cell marked X. How did they differ, and which one did the search keep?
5. So what must the search remember besides the cell?
6. Draw one copy of the grid for each removal count. When does a step stay in its copy, and when does it move to the next? Show `two-grids`, then step through it.
7. The end comes off the queue. Why can't a shorter route turn up later?
8. How many states can there be on a 40 by 40 grid when `k` is 1,600?
9. Take a route that only goes down and right. How many cells lie between its ends, and what would a bigger budget add? Show `cap`.

## Traps

- **Visiting each cell once.** Ask whether the first arrival at the middle cell can still remove an obstacle. Let them run `visited-cell-trap`.
- **Treating obstacles as walls.** Ask what happens when both ways out of the start are blocked. Let them run `example-3`.
- **Capping the removals one too low.** Ask how many cells lie between the corners of a 2 by 2 grid. Let them run `two-by-two-cap`.
- **A cap below zero.** Ask what `m + n - 3` is in a grid of one cell. Let them run `single-cell`.

## Prerequisites

- Breadth-first search with a queue, and why the first arrival takes the fewest steps.
- Checking that a neighbour is inside the grid.
- Turning a row, a column and a count into one array index.
