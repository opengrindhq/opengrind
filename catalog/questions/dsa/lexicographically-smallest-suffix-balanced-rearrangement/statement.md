You are given a string `s` of lowercase letters and an integer `k`. Rearrange the letters of `s` into a new string that uses each letter exactly as often as `s` does.

A rearrangement is good when every suffix of it keeps the letter counts close together. Take any suffix (the last few letters, the whole string included, and the empty ending too). For any two different letters that appear in `s`, their counts in that suffix must differ by at most `k`. A letter that is missing from the suffix counts as zero.

Return the lexicographically smallest good rearrangement, or `-1` if no good rearrangement exists.

## Constraints

- `1 <= s.length <= 30`
- `s` has at most 4 different letters
- `0 <= k <= 30`
