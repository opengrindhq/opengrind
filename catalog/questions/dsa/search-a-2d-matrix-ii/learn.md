## Pattern

Walk the grid from a corner, where each comparison rules out a whole row or a whole column.

## Key insight

From the top right corner, a bigger value rules out its column and a smaller value rules out its row. Every comparison throws one of them away.

## Questions that lead there

1. Checking every cell is correct. How many cells is that at the largest size?
2. Each row is sorted. Does that let you check one row faster than looking at every cell?
3. Pick a corner. Which of its neighbours are bigger, and which are smaller?
4. If that corner is bigger than the target, what can you say about the rest of its column?
5. If it is smaller, what can you say about the rest of its row?
6. So what does each comparison let you drop?

## Traps

- **Searching each row, but never the last column.** Let them run `last-column-hit`.
- **Stopping at the first bigger value.** Ask: "Is the value you stopped on the target?" Let them run `gap-miss`.
- **Moving the wrong way.** Ask which way a bigger value points from the corner. Let them run `middle-hit`.

## Prerequisites

- Binary search on a sorted list.
- Reasoning about what a sorted row and a sorted column say about one cell.
