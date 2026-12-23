## Rescan the row, column and box for each cell

Rows and columns are easy to see. The boxes are easy to forget, and two equal digits can share a box without sharing a row or a column.

So take each filled cell and check all three. Count its digit in its row, then in its column, then in its box. The cell counts itself, so a count of 1 is fine. A count above 1 is a repeat, and the board is invalid.

The box needs its top-left corner. Whole-number division gives it: `top = 3 * (r // 3)` and `left = 3 * (c // 3)`. Columns 6, 7 and 8 all get `left = 6`.

The picture below runs this on the fourth example. Watch the 5s and the 3s: each appears twice on the board, but never twice inside the tinted cells.

<figure data-figure="rescan"></figure>

This is correct, because every filled cell is checked against all three rules. It also repeats itself. Each filled cell reads 27 cells, so a full board takes 81 × 27 = 2,187 reads. The size is fixed, so that is still O(1). On an n by n board it would be O(n³) time, with O(1) space.

## Keep seen digits for each row, column and box

The rescan reads the same row again for every digit in it. We only need to know one thing about that row: which digits it has already shown us.

So keep a set of digits for every row, every column and every box. That makes 27 sets. Walk the board once and skip the empty cells. Each filled cell asks its three sets if they have its digit. If one does, the board is invalid. If none does, the digit joins all three.

The boxes are numbered 0 to 8, left to right and top to bottom. The box of a cell is `(r // 3) * 3 + c // 3`. For row 1, column 7 that is 0 × 3 + 2 = 2.

The picture below runs this on the same board. Each step shows the sets as the cell finds them, before its digit joins. Watch box 2 in the last two steps: the first 8 joins its set, and the second 8 finds it there.

<figure data-figure="seen"></figure>

### Why nothing is missed

Take any two equal digits that break a rule. They share a row, a column or a box, so they share a set. The walk reaches one of them first and puts it in that set. The later one finds it there.

A valid board never fails, because a digit is only found in a set when an earlier cell of that same row, column or box put it there.

### Traps

- **Leaving out the boxes.** On the test `box-only-trap`, two 3s share only a box. Checking rows and columns alone returns `true`, but the answer is `false`.
- **Counting the dots.** On `two-blanks-trap`, two empty cells sit in one row. Treated as a digit, the dot looks like a repeat. Skip it before any check.
- **A box number that isn't unique.** Adding `r // 3 + c // 3` gives two different boxes the same number, so they share a set. The test `box-index-collision` catches it.

### Cost

There are 81 cells, and each asks three sets once. A lookup takes constant time, and 27 sets hold at most nine digits each. For this fixed board, both time and space are O(1). On an n by n board, the walk would be O(n²) time and O(n²) space, one step and at most three set entries for each cell.
