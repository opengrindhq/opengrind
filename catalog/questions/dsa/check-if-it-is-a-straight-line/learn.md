## Pattern

Fix a line from two points, then test every other point against it.

## Key insight

Two steps lie along the same line exactly when a product of their parts is equal. Comparing products works for every line, including vertical ones, and needs no division.

## Questions that lead there

1. Two points make a line. What would a third point need to satisfy?
2. How would you write that as a comparison of the steps?
3. What goes wrong if you divide to get a slope? Think about a vertical line.
4. Which points must you check, and how many are there?
5. Test your check on the first three points of a list where only the last one is off the line.

## Traps

- **Checking only a few points.** Ask what happens to the points after the third. Let them run `bent-at-end`.
- **Treating a vertical line as not straight.** Ask whether a straight up-and-down line is straight. Let them run `vertical-line`.
- **Starting the loop one point late.** Ask which point never gets checked. Let them run `skipped-third`.

## Prerequisites

- Coordinates and steps between two points.
- Multiplying and comparing integers.
