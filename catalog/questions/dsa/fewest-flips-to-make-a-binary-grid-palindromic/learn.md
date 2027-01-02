## Pattern

Count mismatched mirror pairs, once over the rows and once over the columns, and keep the smaller count.

## Key insight

Within the rows, each cell has at most one partner across the middle. So a pair that differs costs exactly one flip, and no flip helps two pairs.

## Questions that lead there

1. Show `question`. What makes row 1 palindromic and row 0 not?
2. We may fix all the rows or all the columns. Can we price the two jobs separately?
3. If you flip a cell in row 0, does any other row change? So how do the prices of the rows combine?
4. How could you test one row with no cleverness at all? Show `reversed-rows`, then step through it.
5. In row 0, all four positions differ from the copy. Why are two flips enough?
6. Which cell must the first cell agree with? Which one must the second agree with? Write the partner's column from `left` and `n`.
7. Can one flip ever fix two pairs of the same row? Show `row-pairs`, then step through it.
8. What goes wrong if the loop goes through the whole row? Show `counted-twice`.
9. Now the columns. Do we start from the fixed rows or from the grid as given? Show `column-pairs`, then step through it.
10. What happens to the middle row when the number of rows is odd?
11. You have two prices. Which one do you return, and why not their sum?

## Traps

- **Counting each pair twice.** Ask how many cells of the row 1, 0 need a flip. Let them run `double-count-trap`: walking the whole row returns 2, not 1.
- **Adding the two prices.** Ask whether both jobs have to be done. Let them run `example-1`: the sum is 5, and the answer is 2.
- **Pricing only the rows.** Let them run `example-3`: the rows need 3 flips and the columns need none.
- **A partner that is off by one.** Ask which column pairs with column 0. With `n - left` the partner of column 0 is outside the grid, which shows on `example-1`.

## Prerequisites

- Walking a grid by rows and by columns.
- Checking that a list reads the same both ways by comparing its two ends.
