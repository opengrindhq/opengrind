A ferry company numbers the seats along one row of its top deck. Each row of `ferry_seats` is one seat. `seat_no` is its number, and `is_free` is 1 when the seat is free and 0 when it is taken.

Seat numbers are unique, but a number can be missing: then no such seat exists. Two seats are next to each other only when both exist and their numbers differ by exactly 1.

Return the `seat_no` of every free seat that has at least one free seat next to it, on either side.

No column is ever NULL.

## Output

One column, `seat_no`, in ascending order. Each seat appears once, however many free seats are next to it. If no seat qualifies, return no rows.
