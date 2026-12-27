Write a tracker that stores scores from a timed exam. Each record is a pair of integers: a time and a score.

- `record(time, score)` adds one record. Its time is always later than the time of every earlier record.
- `total_score(start_time, end_time)` returns the sum of the scores whose time is from `start_time` to `end_time`, counting both ends. If no record fits, it returns 0.

A new tracker holds no records. The two calls can come in any order, so more records may arrive after a query.

The picture shows the first example: three records, then three queries.

<figure data-figure="question"></figure>

There can be many queries, so reading every record on each one is too slow. The tests check only the answers and a time limit. Aim for about `O(log n)` per query, where `n` is how many records are stored.

## Constraints

- The number of calls to `record` and `total_score` together is at most `10^5`.
- For `record`: `0 <= time <= 10^9` and `0 <= score <= 100`.
- Times passed to `record` are strictly increasing.
- For `total_score`: `0 <= start_time <= end_time <= 10^9`.
