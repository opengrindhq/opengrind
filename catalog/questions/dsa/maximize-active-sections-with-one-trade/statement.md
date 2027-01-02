You are given a string `s` of `1`s and `0`s. A `1` is an active section and a `0` is an inactive one.

A run is a stretch of equal characters that can't be made longer on either side.

You may make at most one trade. A trade has two steps, in this order:

1. Pick a run of `1`s with a `0` on both sides. Turn all of it into `0`s.
2. In the string as it is now, pick a run of `0`s with a `1` on both sides. Turn all of it into `1`s.

When you check the sides of a run, imagine an extra `1` before the start of `s` and another after its end. These two are never changed and never counted.

<figure data-figure="question"></figure>

Return the largest number of active sections `s` can have after at most one trade.

## Constraints

- `1 <= s.length <= 10^5`
- Each `s[i]` is `0` or `1`.
