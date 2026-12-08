For a string, a letter is unique in that string when it appears exactly once in it. For any string t, let `unique_count(t)` be the number of unique letters in t. For example, in `SKYLINE` every letter appears once, so its count is 7.

Given a string `s`, add up `unique_count(t)` over every substring t of `s`. A substring is a run of consecutive characters of `s`. Substrings are counted by where they sit: two equal substrings at different places both count.

Return that total. The inputs are chosen so that the answer fits in a 32-bit signed integer.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the capital letters A to Z
- The answer fits in a 32-bit signed integer for every input given
