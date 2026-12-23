The table `choir_roster` has one row for each member of a choir. `member_name` is the name as the member typed it, so capitals can be anywhere in it. It is never NULL. Every name has at least one letter and uses only the letters A to Z.

Return every member's name with a capital first letter and small letters after it.

- A name that already has this form stays the same, and its row still comes back.
- A name with one letter becomes a capital.
- Two members may end up with the same name. Keep both rows.

If the table is empty, return no rows.

## Output

Two columns: `roster_id` and `tidy_name`, the rewritten name. Sort the rows by `roster_id`, smallest first. No two members share a `roster_id`.
