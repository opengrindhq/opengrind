## Compare every pair

An interval `[a, b]` is covered by `[c, d]` when `c <= a` and `b <= d`. So for each interval, look through the others for one that covers it. If none does, the interval stays. With at most 1,000 intervals that is about a million checks, which is fast enough, so the time is O(n²) and the space is O(1).

## Sort by start, then scan with the furthest end

Sort the intervals by their start. Only an interval that starts no later than another can cover it, so when the scan reaches an interval, every interval that could cover it has already been seen. For each of them, what matters is only how far they reach. Keep that as the furthest end seen so far.

An interval is covered exactly when its end does not pass the furthest end. Otherwise it is new, so count it and move the furthest end up to its end.

Equal starts need care. Put the longer interval first, so that any interval sharing its start has a smaller end and is found to be covered.

Here is the scan on the first example, `[[0, 6], [1, 2], [4, 6], [5, 9]]`. The furthest end starts below every end.

| Interval | End | Furthest end before | End past it? | Counted | Furthest end after |
|---|---|---|---|---|---|
| [0, 6] | 6 | none | yes | yes | 6 |
| [1, 2] | 2 | 6 | no | no | 6 |
| [4, 6] | 6 | 6 | no | no | 6 |
| [5, 9] | 9 | 6 | yes | yes | 9 |

Two intervals are counted, so the answer is 2. The sort takes O(n log n) time, the scan O(n), and the space O(n) for the sorted copy.
