## Pattern

Dynamic programming on a grid: one height for each cell, worked out from three cells in the row just finished.

## Key insight

The height of a fertile cell is one more than the smallest of the three heights below it. A cell of height `h` starts `h - 1` pyramids, so the heights give the count. The same walk from the top row down counts the inverse pyramids.

## Questions that lead there

1. Show `question`. Which cell is the apex of each tinted shape, and how many rows does each have?
2. How would you count them all with no cleverness? Show `every-apex`, then step through it.
3. If a pyramid of height 3 fits at an apex, how many pyramids start there?
4. Two apexes side by side each grow a tall pyramid. Which cells get read twice?
5. Suppose you know how tall a pyramid fits at every cell of the row below. Show `three-below`, one cell at a time. Before the last part, ask: how tall can the purple cell be?
6. Two of the cells below have height 2. Why can't the purple cell get 3?
7. Which row do you fill first, and what does it hold? Show `walk`, then step through the first grid.
8. What has to change for the inverse pyramids? Step through the second grid.
9. Which rows of heights do you still need when you start a new row?

## Traps

- **Looking only straight down.** Ask: "Straight down is fertile. What else does the second row need?" Let them run `straight-below-trap`.
- **Counting a single cell.** Ask how many rows a pyramid must have. Let them run `single-cell`.
- **Counting one pyramid for each apex.** Ask: "Height 3 fits here. Does height 2 fit too?" Let them run `full-five`.
- **Forgetting the inverse pyramids.** Let them run `example-3`, which has two of each.
- **Taking 1 away for barren cells too.** A barren cell has height 0 and adds nothing. Let them run `plus-sign`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Taking the smallest of several values.
