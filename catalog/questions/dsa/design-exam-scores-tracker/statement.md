Write a tracker that stores scores from a timed exam, as pairs of a time and a score.

`record(time, score)` adds one pair. Every new `record` call uses a time larger than the time of every earlier `record` call. A new tracker holds nothing.

`total_score(start_time, end_time)` adds up the scores of the stored pairs whose time lies between `start_time` and `end_time`, counting both ends. If no stored pair fits, the answer is 0.

There can be many calls, so checking every stored pair on each call is too slow. The tests check only the answers and a time limit; aim for about `O(log n)` per call, where `n` is how many pairs are stored.

## Constraints

- The number of calls to `record` and `total_score` together is at most `10^5`.
- For `record`: `0 <= time <= 10^9` and `0 <= score <= 100`.
- Times passed to `record` are strictly increasing.
- For `total_score`: `0 <= start_time <= end_time <= 10^9`.
