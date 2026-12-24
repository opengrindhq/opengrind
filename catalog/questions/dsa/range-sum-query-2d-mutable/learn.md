## Pattern

Partial sums that are cheap to read and cheap to change, in two directions at once: a two-dimensional binary indexed tree, also called a Fenwick tree.

## Key insight

Prefix totals are slow to fix because one cell is counted in so many of them. Store sums of blocks whose heights and widths are powers of two. Then any total from the top left corner is made of a few blocks, and any cell is in only a few. A rectangle is four of those totals, added and subtracted. An update adds the change to the few blocks that hold the cell.

## Questions that lead there

1. Show `question`. Which cells does each sum need, and which one changed between them?
2. What is the plainest way to answer? Show `every-cell`, then step through it. How many cells does each call touch?
3. What does that cost for 5,000 sums over a 200 by 200 grid?
4. If nothing ever changed, what could you store so that a sum never reads the grid?
5. You have the total of everything up to the rectangle's last cell. What do you take away, and what did you take away twice? Show `four-corners`, then step through it.
6. Now a cell changes. Show `fix-totals`, then step through it. Which totals go wrong, and why all of those?
7. What if you fixed only the total at that cell? Show `fix-one-total`, then step through it.
8. So what do we want from each stored sum? How many of them should one cell be in?
9. Show `block-shapes`, then step through it. What rule gives a block's height, and what gives its width?
10. How would you add up the first 3 rows and all 4 columns from blocks? Show `with-blocks`, then step through the first sum. Which block comes next, and when do you stop?
11. Step on to the update. Which blocks hold the cell, and what exactly do you add to each?
12. How many blocks can one update touch in a 200 by 200 grid?

## Traps

- **Fixing one total.** Ask: "Which other totals still hold the old value?" Let them run `update-corner-trap`.
- **Leaving the corner out.** Ask: "How many times did you take that cell away?" Let them run `update-middle`.
- **Adding the new value, not the change.** Ask: "Is the old value still counted in that block?" Let them run `same-cell-set-not-add`.
- **Forgetting to store the new value.** The next change is worked out from the old one. Let them run `same-cell-set-not-add`.
- **Stepping from index 0.** Blocks count from 1. Ask: "What is the lowest set bit of 0, and where does the next step go?"

## Prerequisites

- Prefix sums, and how a range is one total minus another.
- Binary numbers, and the lowest set bit of a number.
- The same idea on a plain list helps: blocks that end at each position.
