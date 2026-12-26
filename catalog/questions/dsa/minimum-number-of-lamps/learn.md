## Pattern

A greedy walk from left to right: at the first cell that still needs light, make the choice that reaches furthest right.

## Key insight

The first dark cell must get a lamp on itself or on a cell beside it. Every cell to its left is lit, so only the cells to its right still matter. The lamp on the cell after it lights all of those that the other choices would light. So that choice is never worse.

## Questions that lead there

1. Show `question`. Which cells does the given lamp light? Which are still dark?
2. How would you find the fewest by brute force? How many sets of free cells are there?
3. Go to the first dark cell from the left. Why must some extra lamp stand on it or beside it?
4. Show `choice` and add its groups one at a time. Which cells does each of the three lamps add? Is any of them ever better than the one furthest right?
5. Could the cell after a dark cell hold a given lamp?
6. Show `walk`, then step through it. How far apart are two red cells, at least?
7. Can one lamp light two red cells? What does that say about every other plan?
8. Show `row-end`, then step through it. What if the last cell is dark?
9. Show `on-the-cell`, then `before-it`. Where does each lamp waste its light?

## Traps

- **The lamp on the dark cell itself.** Ask: "Where else could that lamp stand, and what would it light?" Let them run `lamp-on-leftmost-trap` and step through its picture.
- **The lamp on the cell before.** Ask how many of the cells it lights were dark. Let them run `three-dots` and step through its picture.
- **Ignoring the given lamps' light.** Ask what the given lamp already lights. Let them run `middle-lamp`.
- **The end of the row.** Ask what comes after the last cell. Let them run `single-dot`.

## Prerequisites

- Walking over a string with an index.
- Keeping one flag for each cell in an array.
