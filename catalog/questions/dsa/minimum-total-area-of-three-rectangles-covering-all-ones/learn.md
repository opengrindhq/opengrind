## Pattern

Try every way to split the grid with two straight lines, and price each part by the smallest rectangle around its 1s.

## Key insight

Three rectangles that share no cell can always be separated by two straight lines. Blocking the lines in both directions needs four pairs of rectangles, and there are only three pairs.

## Questions that lead there

1. Show `question`. Why is a 0 inside the orange rectangle, and is that allowed?
2. How many rectangles does a 30 by 30 grid hold? What happens if we test every three of them?
3. Suppose someone hands you three rectangles that share no cell. Can you always draw a straight line between them? Show `line-fits` and step through the columns and the rows.
4. How many pairs must share a column to block every upright line? How many pairs are left for the rows?
5. One side of the first line now holds two rectangles. Why does a second line always fit there?
6. What shapes can two lines make? Let them draw some, then show `six-ways`.
7. Does a rectangle have to fill its part? Show `shrink`, then step to the smallest rectangles.
8. What do three strips cost on this grid? Show `strips`, then step through it. Is 8 the best possible?
9. What changes when the second line cuts only one side? Show `one-side-again`, then step through it. Which shape reaches 7?
10. How can you tell whether a row has a 1 between two columns without looking at each cell?
11. What should a part with no 1s cost? Does the answer still use three rectangles?

## Traps

- **Trying only the strips.** Ask: "Can one rectangle hold a corner while the other two split what is left?" Let them run `corner-trap`: strips give 4, and the answer is 3.
- **Leaving the strips out.** With one row there is no line across, so a crossing never happens. Let them run `one-row-three`.
- **Reading the edges of an empty part.** A part with no 1s has no first row. Code that reads one crashes on `example-1`. Ask what that part should cost.
- **Adding up the whole parts.** Ask what the rectangle really has to reach. Let them run `spread-row`: whole parts always add up to all 7 cells, and the answer is 3.

## Prerequisites

- Looping over a grid.
- Prefix sums along a row or a column.
- The smallest rectangle around a set of cells, from the first and last row and column they use.
