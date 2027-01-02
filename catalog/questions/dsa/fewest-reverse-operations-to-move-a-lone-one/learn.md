## Pattern

Breadth-first search where each cell's next cells form one run, with links that jump over the finished ones.

## Key insight

Sliding the block by one moves the landing by two. So all landings of a cell sit side by side among the even cells or among the odd cells. Links then jump straight to the next free cell in that run.

## Questions that lead there

1. Show `question`. The block from cell 2 to cell 4 is reversed. Where does the 1 go, and why there?
2. If the 1 is on cell `q` and the block runs from `s` to `end`, where does it land?
3. How would you find the fewest moves to every cell, with no cleverness? Show `every-block`, then step through it.
4. When a cell is reached a second time, can that way be shorter?
5. The block slides one cell right. How far does the landing move?
6. So what do all landings of one cell have in common? Show `one-run`, then step through it.
7. Which two blocks are enough to know the whole run?
8. Most of the landings are finished already. How could you avoid looking at them again?
9. What should a finished cell's link say? Show `jump-links`, then step through it up to cell 5's turn.
10. How many lookups can there be in the whole search?

## Traps

- **Refusing a block that holds a banned cell.** Only the landing cell counts. Let them run `window-hits-banned`.
- **Letting a block hang off the row.** Ask which blocks still fit when the 1 is near an end. Let them run `whole-row-from-end`.
- **Keeping even and odd cells in one list.** The next free cell may then be one the 1 can't land on. Let them run `mid-small`.
- **Leaving the start cell free.** Another cell then reaches it again and overwrites its 0. Let them run `two-cells-open`.
- **Forgetting to link the banned cells onward.** The search then lands on them. Let them run `walled-in`.

## Prerequisites

- Breadth-first search with a queue.
- Even and odd numbers, and what adding two does.
- Helpful, not needed: union-find with path compression.
