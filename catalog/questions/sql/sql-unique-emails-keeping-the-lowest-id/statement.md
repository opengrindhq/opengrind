A choir keeps its sign-ups in `choir_roster`, one row for each. `roster_id` is different on every row. No column can be NULL.

The same `email` can be on several rows. Those rows are copies of each other, even when `singer_name` differs. Two emails are the same only if they match exactly, capitals included. Rows with the same `singer_name` and different emails are not copies.

For each email, return only the row with the smallest `roster_id`. Rows can be stored in any order, so a smaller `roster_id` may come after a larger one.

## Output

Three columns, in this order: `roster_id`, `singer_name` and `email`, exactly as they are in that row of the table. Sort by `roster_id`, smallest first.
