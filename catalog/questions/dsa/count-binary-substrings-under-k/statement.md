You are given a binary string `s`, made only of the characters `0` and `1`, and an integer `k`. A binary string is **valid** if it has at most `k` zeros, or at most `k` ones, or both.

You are also given `queries`. Each query `[left, right]` names the part of `s` from index `left` to index `right`, both included.

<figure data-figure="question"></figure>

For each query, count the valid substrings of its part. A substring is one or more characters in a row. Substrings are counted by position, so the same text at two places counts twice.

Return the counts in the same order as `queries`.

## Constraints

- `1 <= s.length <= 10^5`
- Each character of `s` is `0` or `1`.
- `1 <= k <= s.length`
- `1 <= queries.length <= 10^5`
- Each query is `[left, right]` with `0 <= left <= right < s.length`.
- All queries are different.
