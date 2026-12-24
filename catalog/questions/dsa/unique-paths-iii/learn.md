## Pattern

Depth-first search with backtracking: follow one walk as far as it goes, then undo its last step and try the next move.

## Key insight

Carry the number of cells covered. A walk counts only when it stands on the finish with every open cell covered. A cell is marked only while the walk is on it or past it, so stepping back frees it for the next walk.

## Questions that lead there

1. Show `question`. How many cells must a walk visit here, and which ones don't matter?
2. Is there a shorter way to the finish? Why doesn't it count?
3. At the start, could you tell which move will miss a cell later? So what is left to do, on a grid of 20 cells?
4. From one cell, which moves are allowed? Show `every-walk` and step through it up to the first time it reaches the finish.
5. What must the walk know when it reaches the finish?
6. May it carry on through the finish to pick up the missing cells?
7. Step on to the dead end. Which cells should be free before the next walk, and why? Step on and see the next walk use them.
8. What would happen if they stayed marked? Ask for a guess, then show `never-freed` and step through it.
9. How many moves can a cell have left once the walk has come in? What does that say about the time?

## Traps

- **Counting any walk to the finish.** Ask: "Does a walk that skips a cell still count?" Let them run `uncovered-trap`.
- **Never freeing a cell.** Ask: "What does a stuck walk leave behind for the next one?" Let them run `example-4`.
- **Counting blocked cells in the total.** Ask: "Which cells must be covered?" Let them run `example-4`.
- **Moving only right and down.** Ask: "Which moves does the question allow?" Let them run `leftward-trap`.
- **Counting a walk that covers everything but ends elsewhere.** Ask: "Where must the last cell be?" Let them run `finish-in-the-middle`.

## Prerequisites

- Recursion, and how a call adds up what the calls it made return.
- Walking a grid up, down, left and right, and checking that a cell is inside it.
