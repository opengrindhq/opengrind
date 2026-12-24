There are `n` people, labelled from `0` to `n - 1`. At first nobody is friends with anybody. Each log `[timestamp, a, b]` says that people `a` and `b` became friends at that time. The logs can come in any order.

Friendship goes both ways and never ends. Two people are acquainted if they are friends, or if a chain of friends links them.

Return the earliest timestamp at which every person is acquainted with every other person. If that never happens, return `-1`.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100`
- `1 <= logs.length <= 10^4`
- `logs[i].length == 3`
- `0 <= timestamp <= 10^9`, and all timestamps are different
- `0 <= a, b <= n - 1` and `a != b`
- Each pair of people appears in at most one log.
