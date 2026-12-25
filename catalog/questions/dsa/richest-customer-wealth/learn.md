## Pattern

A running maximum. Add up one row at a time, and keep only the best total so far.

## Key insight

A customer's wealth is the total of one row. A beaten total can never be the answer, because someone already holds more. So the best total so far is the only number to carry from one row to the next.

## Questions that lead there

1. Show `question`. Which numbers belong to one customer, a row or a column?
2. How much does customer 0 hold? How did you work it out?
3. Customer 1 has the largest balance in the grid. Does that make them the richest?
4. You could write down every customer's total and search the list. Which of those totals would you never look at again?
5. So what do you need to remember as you go down the grid?
6. Show `scan` at its start, then step through it. Before each step, ask: will the orange line move?
7. At the last row, the total ties with the best. Why does that change nothing?
8. What should the best be before any row is added up? Why is that safe here?

## Traps

- **Taking the largest single balance.** Ask: "Does the biggest single balance always belong to the richest customer?" Let them run `split-accounts`.
- **Adding down the columns.** Ask: "Whose balances does one column add up?" Let them run `one-rich-bank-row`.
- **Not setting the total back to 0 for each row.** Ask: "What does the total hold when the second customer's row begins?" Let them run `all-equal-grid`.

## Prerequisites

- Loops over a list of lists.
- Adding up a list with a running total.
