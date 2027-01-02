## Pattern

Work out which cells of a grid are allowed, then search the allowed cells from several starting cells at once.

## Key insight

Walk outward from each guard, not from each cell. A view stops at the next block or guard, so a cell is walked at most once in each direction. After that, the question is only whether safe cells join a safe corner to the target.

## Questions that lead there

1. Show `question`. Which cells does the guard see? Which corners can the walker enter?
2. Why doesn't the grid itself tell you which cells are safe?
3. Take one empty cell. How could it find out whether a guard sees it? Show `cell-by-cell`, then step through it.
4. In an open grid of 300 by 300, how many cells does one cell look along? How many is that for all of them?
5. Which cells repeat each other's work? Who could answer for all of them in one walk?
6. Show `views`, then step through it. What stops a view? What happens to the cell behind the block?
7. Could two guards walk the same cell in the same direction? So how many times is a cell walked at most?
8. The safe cells are known. The walker may enter at several corners. Which one should you start from?
9. Show `walk-in`, then step through it. Why does the walker never reach some of the safe cells?
10. What does it mean when the queue runs out before the target comes off it?

## Traps

- **Looking only right and down.** Ask: "What is to the left of this guard?" Let them run `guard-sees-left`.
- **Looking past a block.** Ask what the block does to the corner behind it. Let them run `block-shields-corner`.
- **Entering at a corner without checking it.** Ask what stands on each corner. Let them run `blocked-corners`.
- **Entering only at the top left corner.** Ask what happens when a guard stands there. Let them run `guard-in-corner`.

## Prerequisites

- Walking a grid by row and column, with checks at the edges.
- A queue: the first item in is the first out.
