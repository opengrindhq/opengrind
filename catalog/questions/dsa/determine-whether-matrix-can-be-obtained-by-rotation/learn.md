## Pattern

Apply a fixed transformation a few times, and compare the result with the target after each step.

## Key insight

A clockwise quarter turn is a fixed rule for moving every cell. Only four results can ever appear, and the fourth turn gives back the start, so trying each result once settles the question.

## Questions that lead there

1. Where does the top-left cell end up after one quarter turn?
2. How many different grids can a turn produce before it repeats?
3. Does a grid that already equals the target need any turns at all?
4. Take a 2 by 2 grid with a single 1 in the top-left. Where is that 1 after one turn, after two?
5. When can you stop checking, and what do you return if no result matched?

## Traps

- **Stopping after one turn.** Ask what happens when the match needs two turns. Let them run `trap-half-turn`.
- **Skipping the zero-turn case.** Ask whether a grid that already matches needs any turning. Let them run `trap-no-turn`.
- **Reflecting instead of turning.** Swapping rows and columns without reversing the rows mirrors the grid. Let them run `reflection-not-rotation`.

## Prerequisites

- Two-dimensional lists and their indices.
- Comparing two grids cell by cell.
