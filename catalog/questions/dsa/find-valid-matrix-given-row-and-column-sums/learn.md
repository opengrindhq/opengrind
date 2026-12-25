## Pattern

Greedy fill of a grid. Each cell takes as much as its row and its column still need, and is never changed again.

## Key insight

A cell can take at most the smaller of two needs: its row's and its column's. Taking exactly that finishes one of them. Every amount comes off one row and one column, so the two sides always need the same in total, and they run out together.

## Questions that lead there

1. Show `question`. Which totals does the top-left cell count towards?
2. What is the most that cell can hold, and what goes wrong if it holds more?
3. Add up the row totals, then the column totals. What do you notice, and must it be so?
4. Show `one-line` with only the two sets of totals. Where one row meets one column on this line, what could that length stand for? Now show the pieces.
5. Go back to the top-left cell and give it all it can hold. What do its row and its column still need?
6. One of those two now needs nothing. What must its later cells hold?
7. What do you do at the next cell? Show `fill`, then step through it.
8. Could a row reach its last cell and still need something? Compare what the rows need with what the columns need.
9. What goes wrong if you reduce only the row's need? Show `column-forgotten`, then step through it.

## Traps

- **Forgetting the column.** Ask: "You placed 5 in this cell. Who needs less now?" Let them run `column-trap`.
- **Filling only the diagonal.** Ask what a row still needs after its diagonal cell is filled. Let them run `diagonal-trap`.
- **Swapping rows and columns.** Ask how many rows the answer has when there is one row total and two column totals. Let them run `one-row`.

## Prerequisites

- Two-dimensional lists, and visiting them row by row.
- Taking the smaller of two limits.
- Why adding a grid up by rows or by columns gives the same number.
