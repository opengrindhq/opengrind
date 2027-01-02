## Pattern

A prefix pass and a suffix pass with a set, run along each diagonal of a grid.

## Key insight

One step down a diagonal adds exactly one cell to the side above. So a set carried along the walk always has that side's count ready. A second walk from the bottom end does the same for the side below.

## Questions that lead there

1. Show `question`. Which cells count for the orange cell, and on which side is each?
2. If a side holds 4 and 4, what is its count? What could you collect the values in, so a repeat counts once?
3. How would you fill in the answers with no cleverness at all? Show `each-cell`, then step through it.
4. Two cells are neighbours on the same diagonal. How much of the work for the first is done again for the second?
5. Move one cell down a diagonal. What changes on the side above?
6. So what would you carry with you? Show `walk-down`, then step through it.
7. At each cell, which comes first: writing the count, or adding the cell's own value?
8. The side below is still ahead of you. Where could you start, so that it is already behind you? Show `walk-up`, then step through it.
9. What has to happen to the set between the two walks?
10. Show `gaps`, then step through it. Which cells does a diagonal start from, and how do you avoid starting the corner twice?

## Traps

- **Counting cells, not distinct values.** Ask how many different values two equal cells hold. Let them run `repeat-on-diagonal`.
- **Keeping the old set for the second walk.** Ask what the set holds as the walk back begins. Let them run `example-1`: the top-left answer becomes 2 instead of 1.
- **Adding the cell before writing the count.** Ask whether the cell is on its own side. Let them run `example-4`: the top-left answer comes out wrong.
- **Starting only from the top row.** Ask which diagonals never touch it. Let them run `rising-values`: the cells under the main diagonal stay 0.

## Prerequisites

- Reading a grid by row and column.
- A set, and its size as a count of distinct values.
