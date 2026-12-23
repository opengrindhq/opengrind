A ferry line numbers its paper tickets from 1 upwards. Each row of `ferry_tickets` is one ticket: its number, `ticket_no`, and the `passenger` name printed on it. `ticket_no` is the primary key, so it is never NULL and never repeats.

Some numbers have no row, because the ticket was never sold or was thrown away. Return every whole number from 1 up to the highest `ticket_no` that has no row.

Count from 1 even when the lowest ticket is higher. If the table is empty, return no rows.

## Output

One column, `missing_no`, with one row for each missing number, in ascending order.
