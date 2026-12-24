A row has `n` seats numbered from `0` to `n - 1`. Students arrive one at a time, and each takes a free seat by the same rules:

- If the row is empty, the student takes seat `0`.
- Otherwise, the student takes the free seat that is farthest from its nearest taken seat.
- If several free seats tie, the student takes the one with the lowest number.

The distance between two seats is the difference of their numbers. The picture shows a row of eight seats after two students have sat down.

<figure data-figure="question"></figure>

Build a class `ExamRoom` that keeps track of the row:

- `ExamRoom(n)` creates a row with `n` seats, all free.
- `seat()` seats the next student and returns the number of the seat they take.
- `leave(p)` frees seat `p`, because the student sitting there leaves.

## Constraints

- `1 <= n <= 10^9`
- `seat()` is only called while at least one seat is free.
- `leave(p)` is only called for a seat that is taken.
- At most `10^4` calls are made to `seat` and `leave` in total.
