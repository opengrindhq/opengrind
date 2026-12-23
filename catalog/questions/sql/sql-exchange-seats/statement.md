A choir sits in numbered seats. Each row of `choir_seats` is one singer in one seat. The seats are numbered 1, 2, 3 and so on with no gaps, and each seat has exactly one singer. Two singers can have the same name. No column is ever NULL. `row_key` is only the order in which the rows were typed in, so ignore it.

The singers swap seats in pairs: seat 1 with seat 2, seat 3 with seat 4, seat 5 with seat 6, and so on. If the number of seats is odd, the singer in the last seat stays there.

Return every seat with the singer who sits in it after the swaps. An empty table gives no rows.

## Output

Two columns, in this order: `seat_no` and `singer`. One row for each seat, in ascending order of `seat_no`.
