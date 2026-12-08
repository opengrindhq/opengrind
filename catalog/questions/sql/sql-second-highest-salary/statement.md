A ferry company keeps one row for each deckhand. Each row of `deckhands` is one deckhand. `hourly_rate` is what that deckhand is paid per hour, in whole pounds. It is never NULL. Several deckhands can share the same rate, and the table can be empty.

Return the second-highest rate among the different amounts paid. Two deckhands on the top rate do not make a second place. The top amount counts once, so the second place is the next lower different amount.

If there is no second different amount, because the table is empty or every deckhand is paid the same rate, return one row holding NULL. Never return zero rows.

## Output

One column, `second_rate`, with exactly one row. That row holds the second-highest different hourly rate, or NULL when there is none. The rows can come in any order.
