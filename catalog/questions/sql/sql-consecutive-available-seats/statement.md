A ferry company numbers the seats along one row of its top deck. Each row of `ferry_seats` is one seat. `seat_no` is the seat's number. It is unique, but numbers are not always consecutive: a number can be missing altogether, and that means there is no seat with that number. `is_free` is 1 when the seat is free and 0 when it is taken. It is never NULL.

Two seats sit next to each other when their numbers differ by exactly 1 and both seats exist in the table. A seat whose neighbouring number is missing has no seat beside it on that side, so it is not next to anything there.

Return the `seat_no` of every free seat that sits next to at least one other free seat, on either side. A taken seat is never returned. A free seat is returned once, however many free seats sit next to it. If no seat qualifies, the result is empty.

## Output

One column, `seat_no`, with one row for each qualifying seat. Rows come in ascending order of `seat_no`. Each seat number appears at most once.
