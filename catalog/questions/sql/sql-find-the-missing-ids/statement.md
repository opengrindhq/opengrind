A ferry line numbers its paper tickets from 1 upwards. Each row of `ferry_tickets` is one ticket that was issued and taken up, with its `ticket_no` and the `passenger` name printed on it. `ticket_no` is the primary key, so no two rows share a number, and it is never NULL. It holds whole numbers from 1 upwards.

Some numbers in that range have no row, because the ticket was never sold or was torn up and removed. A number is missing when no row has that `ticket_no`.

Return every missing ticket number that lies from 1 up to the highest `ticket_no` in the table. Count from 1 even when the lowest ticket in the table is larger than 1. Every absent number counts, including each one inside a long run of absent numbers. Numbers above the highest ticket are not returned. If the table is empty, nothing is returned.

## Output

One column, `missing_no`, with one row for each missing ticket number, in ascending order of `missing_no`. Each number appears once.
