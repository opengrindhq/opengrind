A ferry company keeps one row in `deckhands` for each deckhand. `hourly_rate` is what that deckhand is paid per hour, in whole pounds. No column is ever NULL. Several deckhands can have the same rate, and the table can be empty.

Return the second-highest of the different rates. Deckhands on the same rate count once, so if two share the top rate, the second-highest is the next lower rate.

If there is no second different rate, return one row holding NULL, not zero rows. This happens when the table is empty or everyone is paid the same.

## Output

One row with one column, `second_rate`.
