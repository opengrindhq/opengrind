## Pattern

Read first, write second. Find every zero before changing a cell, then clear by what was found. To save space, keep what was found in the grid's own top row and left column.

## Key insight

A zero you write looks exactly like a zero the grid was given, so nothing written may be read as a zero. Markers in the top row and left column are safe only once two flags have saved whether those lines held zeros of their own.

## Questions that lead there

1. Show `question`. Which cells does the one zero clear?
2. What is the simplest way to do it? Show `clear-on-sight` and step through it up to the first zero.
3. Step once more. The scan reads a zero at row 1, column 2. Was it given? Can the scan tell? Then step to the end.
4. So what must happen before any cell changes? Where would you keep what you found?
5. Show `two-sets` and step through it. Why can't a zero written here clear anything more?
6. The sets cost space. Which cells of the grid could hold "clear this row" and "clear this column"?
7. Show `markers` up to its second step. The top row now reads 1, 0, 0. Which zero says "clear the whole top row"? How would you know?
8. Step through the rest. Why is the top row cleared last, not first?

## Traps

- **Forgetting the top row's or left column's own zeros.** Ask: "After the markers are in, can you tell a marker from a given zero?" Let them run `top-and-inner-zero`.
- **Clearing while searching.** Ask what a zero cleared early does when the scan reaches it. Let them run `example-1`, then `typical-mix`.
- **Clearing the top row before the inner cells.** Ask what every column's top cell says once the top row is all zeros. Let them run `first-row-trap`.
- **Scanning one row short.** Ask: "Does your loop visit the last row?" Let them run `last-row-trap`.

## Prerequisites

- Walking a grid with two nested loops, by row and column number from 0.
- Using a set to remember which numbers were seen.
