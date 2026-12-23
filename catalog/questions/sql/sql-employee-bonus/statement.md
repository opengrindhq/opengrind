A choir pays its members a stipend for the season.

Each row of `choir_members` is one member. `full_name` is never NULL, and two members can share a name.

Each row of `stipends` is the stipend of the member with that `member_id`. A member has at most one row there, and a member who was given no stipend has none. `amount_gbp` is the amount in pounds. NULL means the amount has not been set yet, not that it is zero. A row whose `member_id` matches no member is ignored.

Return `full_name` and `amount_gbp` for every member who has:

- a stipend under 1000 pounds, or
- no row in `stipends`, with NULL shown in `amount_gbp`.

Leave out a member whose stipend is 1000 or more, and a member whose amount has not been set.

## Output

Two columns, `full_name` and `amount_gbp`, with one row for each of these members. If two of them share a name, each gets a row. The rows can come in any order.
