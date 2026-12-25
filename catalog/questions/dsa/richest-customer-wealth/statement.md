A bank has `m` customers and `n` branches. You are given a grid, `accounts`, where `accounts[i][j]` is the balance customer `i` holds at branch `j`. So each row is one customer, and each column is one branch. Both are numbered from 0.

A customer's wealth is the total of their balances across all the branches. Return the wealth of the richest customer. If several customers tie for the most, return the amount they share.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 50`
- Every row has `n` entries.
- `1 <= accounts[i][j] <= 100`
