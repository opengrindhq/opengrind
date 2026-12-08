A choir pays each member a stipend for the season. Each row of `choir_members` is one member, and `full_name` is their name. Each row of `stipends` is the stipend of one member, matched by `member_id`. A member has at most one row in `stipends`. A member with no row in `stipends` has been given no stipend at all.

In `stipends`, `amount_gbp` is the amount in pounds. NULL in that column means the amount has not been set yet. It does not mean zero.

Return `full_name` and `amount_gbp` for every member whose amount is under 1000 pounds, and for every member who has no row in `stipends`. A stipend of exactly 1000 is not under 1000, so that member is left out. A member whose amount has not been set is left out too, because the amount is not known to be under 1000. For a member with no row in `stipends`, the result shows NULL in `amount_gbp`.

## Output

Two columns, `full_name` and `amount_gbp`, with one row for each member who qualifies. The rows can come in any order.
