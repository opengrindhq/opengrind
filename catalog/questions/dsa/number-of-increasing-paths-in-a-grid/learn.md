## Pattern

Counting paths over steps that never loop: work out each cell's count once, after the counts it depends on (dynamic programming in sorted order).

## Key insight

A path from a cell stops there, or goes on as a path from a strictly bigger neighbour. So a cell's count is 1 plus its bigger neighbours' counts, and taking the biggest numbers first makes those ready.

## Questions that lead there

1. Show `question`. What makes a step allowed? Is one cell a path?
2. How would you count the paths with no cleverness at all? Show `every-path`, then step through it.
3. Why does the 6 get walked onto so often? What was wasted?
4. Show `arrows` up to the allowed steps. Can following arrows ever bring you back to the same cell?
5. How many paths start at the 6? Now show the cell with no arrow out.
6. Suppose you knew the counts for the 5 and the 4. How many paths start at the 3? Show the cell with two arrows out.
7. Which order makes sure those counts are ready? Does it matter which of two equal cells comes first?
8. Show `extend`, then step through it. Before the last step, ask what the upper 2 may use.
9. Once every cell has its count, what is the answer? How often was each cell taken?

## Traps

- **Stepping between equal numbers.** Equal is not bigger. Let them run `equal-pair`.
- **Only moving right and down.** A path can climb up or left too. Let them run `upward-climb`.
- **Marking cells as visited within a walk.** Two routes to one cell are two paths. Ask how many paths from the 3 end at the 6. Let them run `example-4`.
- **Taking the smallest numbers first.** The bigger neighbours' counts are not ready yet. Let them run `example-1`.
- **Walking every path.** It is right but too slow. Let them run `rising-grid`.

## Prerequisites

- Walking a grid in four directions, with bounds checks.
- Sorting items by a value.
- Taking a remainder while adding up.
