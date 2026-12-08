You have a list of transactions. Transaction `i` is `[cost, cashback]`. Every transaction must be done exactly once, in whatever order you pick. To do a transaction you need at least `cost` money on hand. After doing it, you have `money - cost + cashback`.

Return the least amount of money you must start with so that every order of the transactions can be finished.

## Constraints

- `1 <= transactions.length <= 10^5`
- `transactions[i].length == 2`
- `0 <= cost, cashback <= 10^9`
