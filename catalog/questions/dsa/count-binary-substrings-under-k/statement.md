You are given a binary string `s` made only of the characters `0` and `1`, and an integer `k`. A binary string meets the k-constraint if it has at most `k` zeros, or at most `k` ones, or both.

You are also given `queries`. Each query `[left, right]` names the part of `s` from index `left` to index `right`, both included. For each query, count the substrings of that part that meet the k-constraint. A substring is a run of consecutive characters. Substrings are counted by position, so the same text at two places counts twice.

Return the answer for every query, in the same order as `queries`.

## Constraints

- `1 <= s.length <= 10^5`
- Each character of `s` is `0` or `1`.
- `1 <= k <= s.length`
- `1 <= queries.length <= 10^5`
- Each query is `[left, right]` with `0 <= left <= right < s.length`
- All queries are distinct.
