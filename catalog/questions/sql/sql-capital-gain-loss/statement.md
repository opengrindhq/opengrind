A record shop buys and sells crates of vinyl. Each row of `crate_moves` is one move of one crate, named by `crate_code`. `move_kind` is 'bought' when the shop paid for the crate, or 'sold' when a customer paid the shop. `pounds` is the amount paid, and it is always positive. No column is ever NULL.

A crate can be bought and sold any number of times, and two moves can have the same amount. Every move counts.

For each crate in the table, find its net: the total of its sold moves minus the total of its bought moves, rounded to two decimals. A loss is a negative number. If a crate has only bought moves or only sold moves, the missing kind counts as 0. An empty table gives no rows.

## Output

Two columns: `crate_code` and `net_pounds`. One row for each crate, in ascending order of `crate_code`.
