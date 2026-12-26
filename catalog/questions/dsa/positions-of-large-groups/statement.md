You are given a string `s` of lowercase English letters. A **run** is a stretch of equal letters next to each other that can't be made longer on either side. For example, `baaaab` has three runs: `b`, `aaaa` and `b`.

A run is **large** if it has `3` or more letters.

Return a list with one pair `[start, end]` for each large run, where `start` and `end` are the positions of its first and last letters. Positions count from `0`. List the pairs from left to right. If no run is large, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(s) <= 1000`
- `s` has lowercase English letters only
