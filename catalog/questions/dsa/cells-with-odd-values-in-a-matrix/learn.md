## Pattern

Split each cell's value into a part from its row and a part from its column. Then count cells in groups, without visiting them.

## Key insight

A cell's value is its row's picks plus its column's picks. The sum is odd when exactly one of the two counts is odd. So the odd cells are where an odd row meets an even column, or an even row meets an odd column.

## Questions that lead there

1. Show `question`. After the first pick, what does each cell hold? Which cell holds 2, and why?
2. How would you get the answer with no cleverness at all? Show `add-each-pick`, then step through it.
3. How many cells does one pick touch? Would the picks give a different grid in another order?
4. Look at one cell. Which picks change it, and by how much each?
5. Can you write its final value as one number plus another? Show `two-parts` and step through it.
6. When is a sum of two numbers odd? Try all four pairings of odd and even.
7. In a column with an odd count, which rows give odd cells? Show `tally` and step through it.
8. How would you get the total by multiplying, without looking at any cell?
9. What if the same pick comes twice? Show `same-pick-twice` and step through it.

## Traps

- **Calling every picked row or column odd.** Ask: "What does the same pick, given twice, do to a cell?" Let them run `twice-same-pick`.
- **Counting all of every odd row and every odd column.** Ask: "What does the cell on both the row and the column of one pick hold?" Let them run `single-cross`.
- **Counting only odd rows with even columns.** Ask: "Can an even row hold an odd cell?" Let them run `skewed-column`.

## Prerequisites

- Counting how many times each value appears in a list.
- Odd and even numbers, and what adding two of them gives.
- Walking a grid by row and column number from 0.
