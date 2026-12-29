A hall has `n` rows of `m` seats. Rows are numbered from `0`, and so are the seats in each row. Every seat starts free, and a booked seat stays booked.

Parties of `k` people arrive one after another. Some want to sit side by side in one row. Others take any free seats, even spread over several rows. Each party names a highest row, `max_row`, and only accepts rows `0` to `max_row`.

<figure data-figure="question"></figure>

Implement the class `ConcertHall`:

- `ConcertHall(n, m)` sets up the hall with every seat free.
- `gather(k, max_row)` seats a party side by side. It finds the lowest-numbered accepted row with `k` free seats next to each other, and books the leftmost such seats. It returns `[row, seat]`, where `seat` is the first seat booked. If no accepted row fits, it books nothing and returns `[]`.
- `scatter(k, max_row)` seats a party anywhere. If the accepted rows hold at least `k` free seats in total, it books exactly `k` of them and returns `true`. It takes the lowest row first, and the lowest free seats in each row. Otherwise it books nothing and returns `false`.

A party may be larger than a row: `k` can be more than `m`.

## Constraints

- `1 <= n <= 5 * 10^4`
- `1 <= m, k <= 10^9`
- `0 <= max_row <= n - 1`
- At most `5 * 10^4` calls in total are made to `gather` and `scatter`.
