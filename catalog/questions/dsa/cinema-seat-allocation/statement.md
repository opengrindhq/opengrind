A cinema has `n` rows, numbered from 1. Each row has ten seats, numbered 1 to 10.

A group of four sits together in one row. It must take one of these three sets of seats:

- seats 2 to 5
- seats 4 to 7
- seats 6 to 9

Some seats are already taken: `reserved_seats[i] = [row, seat]` is one taken seat. A group needs all four of its seats free, and two groups can't share a seat.

<figure data-figure="question"></figure>

Return the largest number of groups of four that can still be seated.

## Constraints

- `1 <= n <= 10^9`
- `1 <= reserved_seats.length <= min(10 * n, 10^4)`
- `reserved_seats[i].length == 2`
- `1 <= reserved_seats[i][0] <= n`
- `1 <= reserved_seats[i][1] <= 10`
- All pairs in `reserved_seats` are distinct, and they come in any order.
