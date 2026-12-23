A ferry company keeps one row in `ferry_tickets` for each ticket it sells. `sold_on` is the day the ticket was sold, as text such as '2026-05-01'. `price` is what the ticket cost, in pounds. Neither is ever NULL. Several tickets can share a day, and some days have none.

Return one row for every calendar day from the earliest `sold_on` to the latest, both included. `revenue` is the total price of the tickets sold that day, rounded to two decimals. It is 0 on a day with no tickets.

If the table is empty, return no rows.

## Output

Two columns: `sale_day`, the date as text in the form YYYY-MM-DD, and `revenue`. Rows come in ascending order of `sale_day`.
