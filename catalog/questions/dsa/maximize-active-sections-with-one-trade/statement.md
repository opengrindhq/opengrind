You are given a binary string `s`. A `1` is an active section, and a `0` is an inactive section.

A run is a maximal block of equal characters in a row.

You may make at most one trade. A trade has two steps, done in order:

1. Pick a run of `1`s that has a `0` on both sides, and turn every `1` in that run into a `0`.
2. In the string as it now stands, pick a run of `0`s that has a `1` on both sides, and turn every `0` in that run into a `1`.

Imagine a `1` added at each end of `s`. Those two added `1`s are never counted, but they do count as sides when a run is checked.

Return the largest number of active sections you can have after making at most one trade.

## Constraints

- `1 <= s.length <= 10^5`
- Each `s[i]` is `0` or `1`.
