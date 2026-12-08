A cinema has `n` rows of seats. Each row has ten seats, numbered 1 to 10 from one side to the other. An aisle runs between seats 3 and 4, and another between seats 7 and 8.

A group of four people sits in four seats of one row. The four seats must be one of these three sets: seats 2 to 5, seats 4 to 7, or seats 6 to 9. Seats 2 to 5 and seats 6 to 9 each have two seats on either side of an aisle, which is why they are allowed. Groups can't share a seat.

`reserved_seats[i] = [row, seat]` means that seat in that row is already taken. Return the largest number of groups of four that can still be seated.

## Constraints

- `1 <= n <= 10^9`
- `1 <= reserved_seats.length <= min(10 * n, 10^4)`
- `reserved_seats[i].length == 2`
- `1 <= reserved_seats[i][0] <= n`
- `1 <= reserved_seats[i][1] <= 10`
- All pairs in `reserved_seats` are distinct.
