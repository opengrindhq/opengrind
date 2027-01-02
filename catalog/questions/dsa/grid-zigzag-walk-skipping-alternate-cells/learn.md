## Pattern

Simulating a walk through a grid, with one value carried from cell to cell.

## Key insight

The walk turns on every row, but the skip doesn't know about rows. All it needs is whether the last cell was kept, and that carries on into the next row.

## Questions that lead there

1. Show `question`. Which way does each row run, and where does the walk enter the second row?
2. How could you deal with the turning first, and the skipping afterwards?
3. Once every value is in one list, which places do you take? Show `write-the-walk`, then step through it.
4. Could you treat each row on its own, and keep its first and third cells? Show `restart`, and stop after the first row. What should happen to the next cell?
5. Step on. Which values are wrong, and why does the last row come out right?
6. For which row lengths does that shortcut work?
7. Back to the list. How much space does it take? What does the skip really need to know about the cells before it?
8. So what would you keep instead of the list, and when would you change it? Show `switch`, then step through it.
9. Look at the kept cells at the end. What shape do they make, and why?

## Traps

- **Starting the skip again on each row.** Ask: "The first row has three cells. Was its last one kept?" Let them run `odd-width-rows`.
- **Walking every row to the right.** Ask which cell is next after the end of the first row. Let them run `smallest-grid`. Don't use `odd-width-rows` for this one: it gives the right answer by luck.
- **Flipping the switch only when a cell is kept.** It turns to skip and never turns back. Let them run `smallest-grid`, where only the first value comes out.
- **Going left on the first row.** Rows count from 0 in the code, so the even ones run right. Let them run `smallest-grid`.

## Prerequisites

- Reading a grid by row and column.
- A loop inside a loop.
- Telling odd from even with the remainder after dividing by 2.
