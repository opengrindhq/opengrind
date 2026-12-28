You are given a string `s` made only of the digits `0` and `1`, and an integer `k`. A substring of `s` is **beautiful** when it holds exactly `k` ones. A substring is a run of neighbouring characters.

Return the shortest beautiful substring. If several share that shortest length, return the lexicographically smallest: at the first position where two of them differ, the one with a `0` there is smaller.

If `s` has no beautiful substring, return an empty string.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `s` contains only the characters `0` and `1`.
- `1 <= k <= s.length`
