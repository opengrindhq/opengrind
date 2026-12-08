You are given two lowercase strings, `s` and `t`. You may delete any number of characters from `t`, including none.

If you delete nothing, the score is 0. Otherwise, let `left` be the smallest position of a deleted character and `right` the largest. The score is `right - left + 1`.

Return the smallest score that makes `t` a subsequence of `s`. A string is a subsequence of another when it can be read off the other by skipping some of its characters, and the order of the remaining characters stays the same.

## Constraints

- `1 <= s.length, t.length <= 10^5`
- `s` and `t` consist only of lowercase English letters
