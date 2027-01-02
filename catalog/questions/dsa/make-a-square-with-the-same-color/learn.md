## Pattern

Check every small window of a grid, and ask how far each one is from the goal.

## Key insight

A 2 by 2 square needs as many changes as it has cells of its rarer color. That is more than one only when it has two black and two white cells.

## Questions that lead there

1. Show `question`. How many 2 by 2 squares fit in this grid, and where do they start?
2. How would you answer this with no cleverness at all? Show `every-change`, then step through it.
3. Why don't we need to try making no change as a separate case?
4. How many squares does that look at, in the worst case?
5. Forget the grid for a moment. A square has three black cells and one white. How many changes does it need?
6. What about four black cells? None? Two?
7. So which counts are fine with at most one change? Show `count-squares`, then step through it.
8. What has to be true of all four squares for the answer to be false? Show `no-way`.

## Traps

- **Looking only for one or three black cells.** Ask how many changes an all-black square needs. Let them run `all-black`.
- **Looking only for mostly black squares.** Ask whether the square may be white. Let them run `example-3`.
- **Counting only the top-left square.** Ask how many squares there are. Let them run `example-4`, where only the last one works.
- **Accepting only squares that are already one color.** That never uses the change. Let them run `example-1`.

## Prerequisites

- Reading a cell of a grid by row and column.
- Two nested loops.
