## Pattern

Try every starting cell, and walk outward one letter at a time, undoing each step when it leads nowhere.

## Key insight

Each cell can be used once on a path, so a path has to remember what it used, and forget it again when it backs out. Done that way, every path is tried once from each start, and a path dies at the first letter that does not match.

## Questions that lead there

1. Where can the spelling start, and how many starting cells are there on a 6 by 6 board?
2. From a cell, how many neighbours can the next letter be in?
3. What stops a path from using the same cell twice?
4. When a branch fails, which cells must be free again for the other branches?
5. How much work does a path do before it dies at a letter that does not match?
6. What is the cost of trying every path of the word's length from every cell, with no pruning?

## Traps

- **Reusing a cell.** Ask whether the word can use the same A twice. Let them run `reuse-trap`.
- **Forgetting to free a cell.** Ask what a failed branch leaves behind for the next branch. Let them run `stale-visit-trap`.
- **Giving up on a one-cell board.** Ask what a search that only looks at neighbours does when the word is one letter and the board is one cell. Let them run `single-cell-match`.
- **Ignoring case.** Ask whether a lower-case letter and its upper-case form are the same letter. Let them run `case-sensitive-miss`.

## Prerequisites

- Recursion and the call stack.
- Grids as graphs: neighbours are the cells up, down, left and right.
