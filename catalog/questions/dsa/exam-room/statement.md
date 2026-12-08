A row has `n` seats numbered from `0` to `n - 1`. Students arrive one at a time and each one takes a free seat.

A student takes the free seat whose nearest taken seat is as far away as possible. If several free seats tie on that distance, the student takes the one with the lowest number. If the row is empty, the student takes seat `0`.

Build a class `ExamRoom` that keeps track of the row:

- `ExamRoom(n)` creates a row with `n` seats, all free.
- `seat()` seats the next student and returns the number of the seat they take.
- `leave(p)` frees seat `p`, because the student sitting there is leaving. Seat `p` is always taken when this is called.

## Constraints

- `1 <= n <= 10^9`
- `seat()` is only called while at least one seat is free.
- `leave(p)` is only called for a seat that is taken.
- At most `10^4` calls are made to `seat` and `leave` in total.
