You are given two strings, `s` and `t`. Count the substrings of `s` that do not contain `t` as a subsequence, and return that count.

A substring is a run of one or more letters that sit next to each other in `s`. All of `s` is one too. A substring contains `t` as a subsequence when you can find every letter of `t` in it, in the same order. Other letters may sit between them.

<figure data-figure="question"></figure>

Count by position: two substrings that start or end at different places count as two, even when their letters are the same.

## Constraints

- `1 <= len(s) <= 2000`
- `1 <= len(t) <= 50`
- `s` and `t` contain only lowercase English letters.
