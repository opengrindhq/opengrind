A choir keeps a roster in the table `choir_roster`. Each row is one member. `member_name` is the name as it was typed in, so the capitals may be anywhere. The column is never NULL, every name has at least one letter, and names use only the plain letters A to Z.

Rewrite each name so that its first letter is a capital and every letter after it is lowercase. A name that already has this form stays the same. A name with one letter becomes that letter in capitals.

Return `roster_id` and `tidy_name` for every row of `choir_roster`, including names that did not need to change. Two members can have the same name after the change, and both rows stay.

## Output

Two columns, `roster_id` and `tidy_name`, with one row for each member of the roster, in ascending order of `roster_id`. `roster_id` is unique, so this order is the only one possible. If the table is empty, the result has no rows.
