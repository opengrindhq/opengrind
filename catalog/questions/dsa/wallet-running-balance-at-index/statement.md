Each number in `transactions` is one transaction on a wallet. A positive number adds money to the balance, and a negative number takes money out. A transaction can also be 0. The balance starts at 0, and it can go below 0.

Given `transactions` and `index`, return the balance right after the transaction at position `index` has been applied. Positions start at 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= transactions.length <= 10^5`
- `-10^4 <= transactions[i] <= 10^4`
- `0 <= index < transactions.length`
