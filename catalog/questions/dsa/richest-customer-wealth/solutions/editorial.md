## Total each row and keep the largest

The adding is easy. The care goes into adding the right numbers together, and into how little you need to remember.

A customer is one row of the grid, so a customer's wealth is the total of one row. The biggest single balance doesn't settle it. In the fourth example, customer 1 has the largest balance in the grid, 9, but holds only 11 in total. Customer 2 has no balance above 6, and holds 15.

One way is to write down every customer's total, then search that list for the largest. It works, but it stores a number for every customer, and most of them are never needed again.

Once a total is beaten, it can never be the answer, because someone already holds more. So one number is enough: the best total so far. Each new row has one question to answer: is its total higher than the best?

The picture below runs this on the fourth example. Watch the orange line in the chart. It moves only when a new column rises above it.

<figure data-figure="scan"></figure>

The line ends at 15, so the answer is 15. Keeping one value and improving it as you go is called a running maximum.

### Why it is correct

After each row, the best is the largest total among the rows added up so far. The first row makes this true, and every later row either raises the best or leaves it alone. After the last row, that covers every customer.

The best starts at 0. That is safe because every balance is at least 1, so the first total always replaces it. A tie needs no special care, since we return the amount and not the customer.

### Three ways to get it wrong

- **Taking the largest single balance.** On `split-accounts` the rows are 5, 5 and 6, 1. The largest balance is 6, but the first customer holds 10.
- **Adding down the columns.** A column mixes different customers together. On `one-rich-bank-row` the largest column total is 11, but the richest customer holds 12.
- **Not setting the total back to 0 for each row.** The second customer then starts with the first one's money. On `all-equal-grid` that returns 36, but the answer is 18.

### Cost

Every balance is read once, so this takes O(m × n) time. A 50 by 50 grid is 2,500 reads. We can't do better, because any balance we skip could be the one that makes its customer the richest.

Only the current total and the best are kept, so the extra space is O(1).
