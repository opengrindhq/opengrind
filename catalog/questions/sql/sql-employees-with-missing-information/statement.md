A bike-share keeps its riders in two tables. Each row of `rider_profiles` is one rider's profile. Each row of `rider_balances` is one rider's balance. A rider has at most one row in each table.

Return the `rider_id` of every rider who has a row in exactly one of them: a profile but no balance row, or a balance row but no profile.

`balance_pence` can be NULL, which means the amount is not recorded yet. That rider still has a balance row.

## Output

One column, `rider_id`, in ascending order. Each rider appears once.
