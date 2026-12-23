## Pattern

Monotonic stack on heights: turn each row into a row of columns standing on it, then close each column when something no taller arrives.

## Key insight

Fix the bottom row, and the grid becomes a row of column heights. Each column then needs one measurement: its full height, stretched both ways until a shorter column stops it. A stack finds both stops in one walk along the row.

## Questions that lead there

1. Show `question`. Which two choices fix a rectangle in the grid?
2. How would you find the best one with no cleverness at all? Show `every-corner`, then step through it.
3. About how many rectangles does a 200 by 200 grid have?
4. Fix the bottom row. How tall can a rectangle be over one column?
5. You move down one row. How do you update each column's height without counting again? Show `floors`, then step through it.
6. For a run of neighbouring columns, which one decides the height? Show `every-run`, then step through it.
7. Let one column set the height. What stops its rectangle on each side?
8. Walk left to right. When do you know a waiting column can't grow any more?
9. You take it off the stack. What does the column now on top tell you? Show `close-columns`, then step through it.
10. The row is over and some columns still wait. What closes them?
11. Why is one measurement for each column enough? Show `settled`, then step through it.

## Traps

- **Forgetting the end of the row.** Ask: "What closes a column that reaches the right edge?" Let them run `rising-edge`.
- **Starting one column too early.** Ask: "The column left on the stack is shorter. Can the rectangle cover it?" Let them run `best-inside`.
- **Keeping a height across a 0.** Ask: "Do the 1s above a gap still reach the floor?" Let them run `comb-rows`.
- **Trying every rectangle.** Ask how many there are, and how many cells each covers. Let them run `full-ones`.

## Prerequisites

- Reading a grid row by row.
- Stacks: push, pop, and looking at the top.
- Widths counted from two positions, both ends included.
