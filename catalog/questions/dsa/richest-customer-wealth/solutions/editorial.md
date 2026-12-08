## Total each row and keep the largest

Each customer is one row of the grid, and a customer's wealth is the total of that row. So the answer is the largest row total.

Go through the rows one at a time. Add up the balances in the row, compare the total with the best total so far, and keep the bigger of the two. Start the best at 0, which is safe here because every balance is at least 1, so every row total is positive.

Every balance is read exactly once, so the time is O(m*n) for m customers and n branches, and the extra space is two numbers. The grid has at most 50 rows and 50 columns, so this is quick.

## Walkthrough on example 1

Take the grid `[[4, 4], [9, 1], [2, 6]]`.

- Row 1: 4 + 4 = 8. The best is 8.
- Row 2: 9 + 1 = 10. The best is now 10.
- Row 3: 2 + 6 = 8. It is less than 10, so the best stays at 10.

The answer is 10, held by the second customer.
