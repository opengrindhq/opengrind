## Pattern

A kept count: carry the answer from one query to the next, and fix it only for what the query changed.

## Key insight

A paint changes one cell, so only the pairs that include that cell can change, two at most. Take off the ones that matched before the paint, then add the ones that match after it.

## Questions that lead there

1. Show `question`. After the first two paints, cells 0 and 2 have the same color. Why is the count still 0?
2. Two uncolored cells both hold 0. Do they count as a pair?
3. How would you answer every query with no cleverness at all? Show `recount`, then step through it.
4. Compare one row of the grid with the row above it. Which columns can differ, and why?
5. How many checks is that for 100,000 cells and 100,000 queries?
6. Say you know the count before a paint. Which part of it is still right afterwards?
7. What must you look at before you change the color, and what after?
8. Show `kept-count`, then step through it. Before each step, ask how many matches are lost and how many are gained.
9. How far can one paint make the count fall? Find the step where that happens.
10. What happens when a cell gets the color it already has?
11. What goes wrong if you only ever add matches? Show `never-removed`, then step through it.

## Traps

- **Adding new matches but never taking off the old ones.** Ask: "This cell matched its neighbour before. Does it still?" Let them run `recolor-trap`.
- **Counting the old matches after the paint.** The old color is already gone, so the two counts are always equal. Let them run `run-of-threes`.
- **Counting two uncolored cells as a match.** Ask what an empty row should give. Let them run `uncolored-neighbours`.
- **Looking past the ends of the row.** In Python, index minus one reads the last cell. Let them run `first-pair-forms`.

## Prerequisites

- Reading and changing a list by index.
- Looping over neighbouring pairs without going past the end.
