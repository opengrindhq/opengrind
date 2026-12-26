## Pattern

Repeat a fixed move until its results start to repeat, and compare each result with the target along the way.

## Key insight

One clockwise quarter turn is a fixed rule: row `i` of the turned grid is column `i` of the old one, read from the bottom up. Four of these turns make a full circle and bring `mat` back. So only four grids can ever appear, and comparing each one with `target` settles the answer.

## Questions that lead there

1. What must be true for the answer to be `true`? Show `question`. Could it be true with no turn at all?
2. Where does the top-left corner go after one clockwise quarter turn? And the bottom-left corner?
3. Which column of the old grid becomes the top row of the turned grid, and in which direction do you read it? Show `turn-rule`, then step through it.
4. Can you write that as a rule for the turned grid's cell at row `i`, column `j`? Check it on a corner.
5. Suppose the grids still differ. When can you stop turning and be sure? Show `reach`, and ask before the last step what the next turn will give.
6. What does the code return when no grid matched, and why is nothing missed?

## Traps

- **Reading the columns from the top down.** This makes a mirror image, not a turn. Show the mirror picture and ask where the top-left corner should have gone. Let them run `reflection-not-rotation`.
- **Never comparing mat itself.** Ask whether a grid that already matches needs a turn. Let them run `trap-no-turn`.
- **Stopping after one turn.** Ask what happens when the match needs two turns. Let them run `trap-half-turn`.

## Prerequisites

- Reading a grid by its row and column numbers, counted from 0.
- Nested loops over rows and columns.
- Comparing two grids cell by cell.
