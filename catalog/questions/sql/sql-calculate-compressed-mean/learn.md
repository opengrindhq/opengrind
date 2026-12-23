## Pattern

A weighted average over rows, where each row stands for several identical orders. We divide by the number of orders, not the number of rows.

## Key insight

A row is a pattern that was placed `times_placed` times. So its items are `items_in_order` times `times_placed`. Add those up for the total items, add up `times_placed` for the number of orders, and divide one by the other as a decimal.

## Questions that lead there

1. Read the row of pattern 2. Say in words what happened at the canteen. (picture: unpack)
2. If we wrote every order on its own line, how many lines would there be, and how many items in all? (picture: unpack)
3. What does the plain average of `items_in_order` count once: a row or an order? (picture: plain)
4. Pattern 3 was placed once. Why does it pull the plain average up so far? (picture: plain)
5. How can one row give all the items of its pattern, without writing the orders out? (picture: weigh)
6. Which two columns do we add up, and what does each total mean? (picture: weigh)
7. Pattern 1 adds no items. If we leave its row out, which total changes, and which way does the average move? (picture: no-items)
8. Both totals are whole numbers. What does SQLite give when it divides one by the other? (picture: divide)
9. How do we keep the fraction, and when do we round? (picture: divide)
10. What does each sum give when the table has no rows, and how many rows does the query return? (picture: nothing)

## Traps

- **Plain average of rows.** The query averages `items_in_order` over the rows, so a rare pattern counts as much as a common one. Ask: "How many orders does the one-item row stand for, and how many does the four-item row?" Let them run `uneven-weights`.
- **Leaving out the empty orders.** A filter drops the rows with no items, and their orders leave the count. Ask: "Is an order that holds nothing still an order the canteen took?" Let them run `zero-items`.
- **Whole-number division.** The two sums are divided as they are, so the fraction is lost before the rounding. Ask: "What does SQLite do with the fraction when both sides are whole numbers?" Let them run `integer-truncation`.
- **One decimal place.** The average is right but rounded too far. Ask: "How many decimal places does the statement ask for?" Let them run `rounding-matters`.

## Prerequisites

- Adding up a column with SUM, and multiplying two columns inside it.
- What an average is: a total divided by a count.
- How SQLite divides two whole numbers, and how to get a decimal.
- Rounding a number to a set number of places.
- NULL: what SUM gives when there are no rows.
