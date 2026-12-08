A second-hand record shop trades in crates of vinyl. Each row of `crate_moves` is one move of one crate. `move_kind` is 'bought' when the shop paid a collector, or 'sold' when a customer paid the shop. `pounds` is the amount of that move and is always positive. `crate_code` names the crate. The moves come in no particular order. A crate can be bought several times, sold several times, or both, and a crate can have only one kind of move. `crate_code`, `move_kind` and `pounds` are never NULL.

For each crate that appears in the table, give its net result: the total of its sold moves minus the total of its bought moves, in pounds, rounded to two decimals. A negative net is a loss and is reported as a negative number. A crate with only bought moves, or only sold moves, still appears, and its missing kind counts as 0 pounds. If the table is empty, nothing is reported.

## Output

Two columns: `crate_code` and `net_pounds`. One row for each crate, ordered by `crate_code` ascending. Each crate appears once.
