## Pattern

Work out each cell of a grid from the small block of cells around it. Read one grid, write another, and cut the block short at the edges.

## Key insight

Everything that touches a pixel is inside the 3 by 3 block around it, so each pixel needs at most nine looks. The averages go into a grid of their own, because later pixels still need the old values. The divisor is the number of pixels that exist in the block, not always nine.

## Questions that lead there

1. Show `question`. Which pixels are averaged for the top left corner? How many would it be for the 8?
2. How would you find the touching pixels with no cleverness at all? Show `whole-grid`, then step through it.
3. How many of the pixels it looks at are kept? What would that cost for an image of 200 by 200?
4. Where can a touching pixel be? So where is it enough to look?
5. Could each average go straight into the image, to save a grid? Show `in-place` and step to the second pixel.
6. Which number did that pixel need, and what did it find there? So what must every average read?
7. Part of a corner's block is outside the image. What should the sum be divided by?
8. Show `block` and step through it. When is the count 4, when is it 6, and when is it 9?
9. What are the counts in an image with only one row?

## Traps

- **Writing into the image while reading it.** Ask: "Does the first pixel still hold the brightness it was given?" Let them run `example-4`.
- **Always dividing by nine.** Ask how many pixels were added up. Let them run `example-1`.
- **Leaving the edges alone.** Ask: "Does a corner pixel touch any others?" Let them run `skips-border`.
- **Rounding up.** Ask what 1.5 rounds down to. Let them run `rounding-down`.

## Prerequisites

- Two nested loops over a grid.
- Checking that a row and a column are inside the grid before reading them.
- Whole-number division, which drops the fraction.
