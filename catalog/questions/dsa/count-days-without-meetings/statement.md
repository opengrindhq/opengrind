You are given a number `days` and a list of `meetings`. The days are numbered 1 to `days`. Each meeting is a pair `[start, end]`, and it is held on every day from `start` to `end`, both included.

The meetings come in any order. They may overlap, and the same meeting may appear more than once.

Return how many of the days have no meeting. If every day has one, return 0.

The picture shows the first example: a row for each meeting, with its days in blue.

<figure data-figure="question"></figure>

## Constraints

- `1 <= days <= 10^9`
- `1 <= meetings.length <= 10^5`
- `meetings[i].length == 2`
- `1 <= start <= end <= days`
