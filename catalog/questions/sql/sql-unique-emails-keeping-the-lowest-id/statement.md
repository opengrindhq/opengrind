A choir keeps a sign-up list in `choir_roster`. Each row is one sign-up. `roster_id` is a number unique to its row. `singer_name` is the singer's name. `email` is the address the singer gave, and it is never NULL. The same email can appear on more than one row. Two emails are the same only if they match exactly, letter for letter, including capitals. Two rows with the same `singer_name` but different emails are two different singers. The order in which rows were typed into the table means nothing.

Return the rows that would remain if, for each `email`, only the row with the smallest `roster_id` were kept. Return all three columns of each row that remains. An email that appears on only one row keeps that row.

## Output

Three columns: `roster_id`, `singer_name`, `email`. One row for each remaining sign-up, sorted by `roster_id` in ascending order. Each email appears at most once.
