## Pattern

A weighted average over rows, where each row stands for several identical orders. The divisor is the number of orders, not the number of rows.

## Key insight

Each row counts as times_placed orders. So the total items is the sum of items_in_order times times_placed, and the number of orders is the sum of times_placed. Divide one by the other as a real number, then round to two decimals.

## Questions that lead there

1. In the example, how many rows are there, and how many orders do they stand for together?
2. The first row holds two orders of one item each. How many items does that row add to the total?
3. In the example the plain average of the two items_in_order values happens to match. If the first row held nine orders and the second only one, would ignoring times_placed still give the right mean?
4. How could a single row tell the sum that it stands for two orders at once?
5. Once you have the total items and the total orders, what does SQLite return when you divide two whole numbers?
6. How many decimal places does the statement ask for, and where in the query should the rounding happen?

## Traps

- **Plain average of rows.** They average items_in_order over the rows and forget that some rows hold far more orders. Ask: "In the skewed table, how many orders does the one-item row stand for, compared with the four-item row?" Run `uneven-weights`.
- **Whole-number division.** They divide the two sums directly, so the fraction is lost before the rounding sees it. Ask: "What type does dividing four by three give in SQLite, and where does the fraction go?" Run `integer-truncation`.
- **One decimal place.** They round to one decimal, which the statement does not allow. Ask: "How many decimal places does the statement ask for, and what does a mean of one point eight five seven become at that precision?" Run `rounding-matters`.
- **Dropping zero-item orders.** They filter out rows with no items, as if an empty order does not count. Ask: "Does an order that holds nothing still count toward how many orders the canteen took?" Run `zero-items`.

## Prerequisites

- Multiplying two columns inside a SUM.
- Summing and dividing totals with SUM.
- Knowing how SQLite divides whole numbers.
- Rounding a number with ROUND.
