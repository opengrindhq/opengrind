## Pattern

Depth-first search with backtracking: try every start, go on one matching letter at a time, and undo each step that leads nowhere.

## Key insight

Check the letter before stepping on a cell, so a wrong letter ends a path at once. Mark a cell only while the path is on it, and free it on the way back, so the next path can use it.

## Questions that lead there

1. Show `question`. Where could the word begin, and where could the second letter be?
2. How would you find the word with no cleverness at all? Show `whole-paths`, then step through it.
3. In the first path, at which letter could you have stopped?
4. How many paths can a 15-letter word make from one start, with up to three ways to go each time?
5. So when should each letter be checked? Show `walk` and step through it up to the first dead end.
6. What stops a path from using the same cell twice?
7. The path is stuck. Which cells should be free before the next start, and why? Step on and see the next path use them.
8. What would happen if they stayed marked? Ask for a guess, then show `never-freed` and step through it.
9. How deep can the recursion go, and where are the marks kept?

## Traps

- **Reusing a cell.** Ask: "Can the path step back onto the cell it came from?" Let them run `reuse-trap`.
- **Never freeing a cell.** Ask: "What does a failed path leave behind for the next one?" Let them run `stale-visit-trap`.
- **Looking at sides before checking for the last letter.** Ask what happens on a board of one cell. Let them run `single-cell-match`.
- **Ignoring case.** Ask whether a small a and a capital A are the same letter here. Let them run `case-sensitive-miss`.

## Prerequisites

- Recursion, and what a call does after the calls it made return.
- Walking a grid up, down, left and right, and checking that a cell is inside it.
