## Pattern

A difference array: record where each range starts and stops, then add the changes up from left to right.

## Key insight

Between the two ends of a range, nothing changes from one cell to the next. So an update needs two writes: add its amount at the start, and take it away just past the end. A running total then gives every cell.

## Questions that lead there

1. Show `question`. What does cell 1 hold at the end, and which updates did you use?
2. How would you do it with no cleverness at all? Show `write-every-cell`, then step through it.
3. How many writes does one update make if it covers the whole row? What about 10,000 of those?
4. Every write in one update adds the same amount. Read the row from left to right: at which cells does that update make a difference from the cell before?
5. So what two numbers would you write down for one update, and in which boxes?
6. Show `two-writes`, then step through it. Before the last step, ask what box 4 will hold.
7. Why does this row have one box more than the answer?
8. Now you have only the changes. How do you get each cell's value back? Work out cells 0 to 3 by hand, then show `add-up` to check.
9. Pick a cell past the end of an update. Why does that update no longer count in the total?
10. What if we took the amount away at the last cell of the range? Show `off-too-early`.

## Traps

- **Switching off at the last cell.** Ask whether the update still covers that cell. Let them run `end-trap`.
- **Setting cells instead of adding to them.** Ask what a cell under two updates should hold. Let them run `overlap-trap`.
- **Overwriting a box of changes.** Two ranges can start at the same cell, so a box is added to. Let them run `same-cells`.
- **No extra box at the end.** Ask where a range that reaches the last cell switches off. Let them run `last-cell-only`.

## Prerequisites

- Arrays and a single pass over them.
- A running total.
