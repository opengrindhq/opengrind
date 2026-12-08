Some people become friends over time, and a log records each new friendship. There are `n` people, labelled from `0` to `n - 1`. Each log is `[timestamp, a, b]`: people `a` and `b` became friends at that timestamp. The logs are not given in time order.

Friendship goes both ways. Two people are acquainted if they are friends, or if one of them is a friend of someone who is acquainted with the other. So a chain of friends links people who never met directly.

Return the earliest timestamp at which every person is acquainted with every other person. If the group never becomes fully acquainted, return `-1`.

## Constraints

- `2 <= n <= 100`
- `1 <= logs.length <= 10^4`
- `logs[i].length == 3`
- `0 <= timestamp <= 10^9`, and all timestamps are different
- `0 <= a, b <= n - 1` and `a != b`
- each pair of people appears in at most one log
