A small credit scheme keeps one row for each wallet in `wallets`, and one row for each payment in `transfers`.

`wallets.holder_name` is the name on the wallet. Two wallets can share a name, and they are still separate wallets. `opening_credit` is the credit the wallet started with, in pounds. A wallet with no transfers is still a wallet.

`transfers` holds one payment. `from_wallet` is the wallet that sent the money, `to_wallet` is the wallet that received it, and `amount` is the pounds moved. Every transfer names two different wallets, and both appear in `wallets`. No column in either table is ever NULL. A wallet can send, receive, do both, or do neither.

For each wallet, the closing balance is its opening credit, plus the amounts it received, minus the amounts it sent. Work out the balance from the full amounts, then round it to two decimals.

For each wallet, `limit_breached` is 'yes' when the rounded closing balance, the same value you return in `closing_balance`, is below zero, and 'no' otherwise. A closing balance of exactly zero is 'no'.

Return one row for every wallet, with `holder_name`, `closing_balance` and `limit_breached`.

## Output

Three columns: `holder_name`, `closing_balance`, `limit_breached`. One row for each wallet. Order the rows by `holder_name` ascending as plain text, then by `closing_balance` ascending. If two rows are equal in both, they are identical, so their order does not matter.
