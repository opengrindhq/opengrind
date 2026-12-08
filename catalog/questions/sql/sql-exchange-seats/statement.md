A choir sits in numbered seats. Each row of `choir_seats` is one singer in one seat. `seat_no` is the seat number, and the seats run 1, 2, 3 and so on with no gaps. Each seat holds exactly one singer, and neither `seat_no` nor `singer` is ever NULL. `row_key` only records the order in which rows were typed in. It says nothing about where anyone sits, so ignore it.

The singers swap places in pairs. The singer in seat 1 moves to seat 2, and the singer in seat 2 moves to seat 1. Seats 3 and 4 swap in the same way, then seats 5 and 6, and so on. If the number of seats is odd, the last seat has no partner, so its singer stays where they are.

Return, for every seat, its `seat_no` and the singer who sits there after the swaps. An empty table gives no rows.

## Output

Two columns: `seat_no` and `singer`. One row for each seat, in ascending order of `seat_no`. Each seat appears once.
