## Pattern

Binary search on the answer. One breadth-first search from every center gives the distances. Then each guess is checked with only the first and last rows and columns that hold a cell too far away.

## Key insight

For a guessed limit, the new center must be within the limit of every cell that is still too far. The first and last far rows decide which rows it can use, and the first and last far columns decide which columns. The guess works when that leaves a block.

## Questions that lead there

1. Show `question`. Which cells are worst off, and where would you put one more center?
2. How would you be sure, with no cleverness at all? Show `every-place`, a part at a time. Ask for a guess before you show the best cells.
3. How much work is that for a 300 by 300 grid?
4. What do you need to know about each cell before you place anything? What if the search started from all the centers at once? Show `rings`, then step through it.
5. Suppose I claim the answer is at most 2. Which cells already have what they need?
6. The rest must all be close to one new center. Looking only at rows, which two of them matter? Why not the ones between?
7. Show `guess`, then step through it. At each new guess, ask which rows are left before you show them.
8. What does it mean when no row is left?
9. If 4 works, what do you know about 5? If 2 fails, what about 1?
10. So which number should we guess first? Show `halving`, then step through it.
11. Could the green block ever hold an old center? Ask how far the red cells would be from it.

## Traps

- **Converting the farthest cell.** Ask: "Does that spot help the other cells that are far away?" Let them run `far-corner-trap`.
- **Counting a cell at exactly the limit as too far.** Ask what "within the limit" means for a cell right at it. Let them run `scattered`.
- **Moving only up, down, left and right.** Ask how far apart two cells that touch at a corner are. Let them run `center-single`.
- **Letting the block run past the grid.** Ask which row is a few below the last one. Let them run `top-row`.
- **Starting the best answer from infinity.** This is for the version that tries every cell. Ask what happens when no cell is empty. Let them run `full-ones`.

## Prerequisites

- Breadth-first search with a queue, on a grid.
- Binary search on a sorted list.
- Prefix sums over a grid help, but the check works without them.
