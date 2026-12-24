A row of seats is numbered from 1 to `n`. At the start every seat is free.

Implement the class `SeatManager`:

- `SeatManager(n)` sets up a manager for seats 1 to `n`, all free.
- `reserve()` takes the free seat with the lowest number, marks it taken, and returns its number.
- `unreserve(seat_number)` marks the taken seat `seat_number` as free again.

`reserve` is only called when at least one seat is free, and `unreserve` is only called on a seat that is taken.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `1 <= seat_number <= n`
- At most `10^5` calls in total are made to `reserve` and `unreserve`.
