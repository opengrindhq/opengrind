You have a batch of transactions. Transaction `i` is `[cost, cashback]`. To do it, you must have at least `cost` money on hand. After it, you have `money - cost + cashback`.

Every transaction is done exactly once, but you don't choose the order.

<figure data-figure="question"></figure>

Return the least money you must start with so that the whole batch can be finished in every possible order.

## Constraints

- `1 <= transactions.length <= 10^5`
- `transactions[i].length == 2`
- `0 <= cost, cashback <= 10^9`
