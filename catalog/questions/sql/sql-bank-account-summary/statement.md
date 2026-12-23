A small credit scheme lets people pay each other from wallets. Each row of `wallets` is one wallet: `holder_name` is the name on it, and `opening_credit` is what it started with, in pounds. Two wallets can share a name, and they are still separate wallets.

Each row of `transfers` is one payment. It moves `amount` pounds from the wallet `from_wallet` to the wallet `to_wallet`. These are always two different wallets, and both are in `wallets`. A wallet can send, receive, do both, or do neither. No column is ever NULL.

For each wallet, return:

- `holder_name`.
- `closing_balance`: the opening credit, plus everything the wallet received, minus everything it sent. Round only this final number, to two decimals.
- `limit_breached`: 'yes' when the rounded `closing_balance` is below zero, and 'no' otherwise. Exactly zero is 'no'.

A wallet with no transfers still gets a row.

## Output

Three columns, in this order: `holder_name`, `closing_balance`, `limit_breached`. One row for each wallet, ordered by `holder_name` ascending as plain text, then by `closing_balance` ascending.
