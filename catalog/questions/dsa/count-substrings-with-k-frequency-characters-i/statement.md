You are given a string `s` of lowercase letters and an integer `k`. Count the substrings of `s` in which at least one letter appears at least `k` times, and return that count.

A substring is a run of one or more letters that sit next to each other in `s`. All of `s` is one too.

<figure data-figure="question"></figure>

Count by position: two substrings that start or end at different places count as two, even when they spell the same letters. If no substring has a letter `k` times, return `0`.

## Constraints

- `1 <= s.length <= 3000`
- `1 <= k <= s.length`
- `s` consists only of lowercase English letters.
