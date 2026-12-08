Each number in `transactions` is one transaction on a wallet. A positive number adds money to the balance, and a negative number takes money out. The balance starts at 0.

Given `transactions` and `index`, return the balance after the transaction at position `index` has been applied. Positions start at 0.

## Constraints

- `1 <= transactions.length <= 10^5`
- `-10^4 <= transactions[i] <= 10^4`
- `0 <= index < transactions.length`
