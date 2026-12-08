A ferry company keeps one row for each ticket it sells. Each row of `ferry_tickets` is one ticket. `sold_on` is the day the ticket was sold, as text such as '2026-05-01', and `price` is what the passenger paid for that ticket in pounds. Neither column is ever NULL. One day can have several tickets, and a day can have none.

Return one row for every calendar day from the earliest `sold_on` in the table to the latest `sold_on`. Both of those end days are included. For each day, give `revenue`: the total price of the tickets sold that day, rounded to two decimals. A day with no tickets has revenue 0.

If the table is empty, return no rows.

## Output

Two columns: `sale_day` and `revenue`. `sale_day` is the date as text in the form YYYY-MM-DD. Return one row for each calendar day in the span, in ascending order of `sale_day`. Each day appears once.
