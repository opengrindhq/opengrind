Call a string alphabetical when each of its letters is exactly one step after the letter before it in the English alphabet. So `mno` is alphabetical, but `mnq` is not. A single letter also counts as alphabetical. The alphabet does not wrap around, so `z` is never followed by `a` in such a string.

You are given a string `s` made of lowercase English letters only. Return the length of the longest substring of `s` that is alphabetical. A substring is a stretch of letters that sit next to each other in `s`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists of only lowercase English letters.
