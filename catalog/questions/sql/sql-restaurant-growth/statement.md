A restaurant keeps one row in `bistro_bills` for each bill. `served_on` is the day of the bill, as text in the form 'YYYY-MM-DD', and `amount_paid` is what the guest paid. No column is ever NULL. A day can have several bills or none.

For a day, take the seven calendar days that end on it: the day itself and the six days before it. Find the total of all bills from those seven days, and the average for a day, which is that total divided by 7. A day with no bills adds 0 but still counts as one of the seven.

Report a day only if both are true:

- It has at least one bill.
- It is at least six days after the earliest `served_on` in the table, so none of its seven days come before the first bill.

Round the total and the average to two decimals. Work out the average from the total before rounding.

## Output

Three columns: `served_day`, `seven_day_total`, `seven_day_average`. One row for each reported day, in ascending order of `served_day`. If no day can be reported, the result is empty.
