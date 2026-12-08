The hall has `n` rows, indexed from `0`. Every row holds `m` seats, also indexed from `0`. Two kinds of bookings arrive one after another:

- a party of `k` people who want to sit side by side in a single row, and
- a party of `k` people who will accept seats wherever they can be found, even spread over several rows.

Every party sets its own ceiling, `max_row`, and only uses rows whose index is at most that value. Ties go to the lower row index first, and then to the lower seat index.

Implement the class `ConcertHall`:

- `ConcertHall(n, m)` sets up the hall with every seat free.
- `gather(k, max_row)` finds the lowest-indexed row, no higher than `max_row`, that still has `k` free seats side by side. It books those seats and returns `[row, seat]`, where `seat` is the leftmost of them. If no such row exists, it books nothing and returns `[]`.
- `scatter(k, max_row)` looks at the rows up to `max_row`. If they hold at least `k` free seats altogether, it books exactly `k` of those seats, starting with the lowest row and the lowest free seats in that row, and returns `true`. Otherwise it books nothing and returns `false`.

## Constraints

- `1 <= n <= 5 * 10^4`
- `1 <= m, k <= 10^9`
- `0 <= max_row <= n - 1`
- At most `5 * 10^4` calls in total are made to `gather` and `scatter`.
