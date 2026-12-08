Given a string `s` of lowercase English letters, count the triples `(i, j, k)` with `i <= j < k` such that the substring `s[i..j]` and the substring `s[j+1..k]` contain the same set of distinct letters.

Indices are 0-based, and both ends of `s[a..b]` are included. Only which letters appear matters: order and repeats are ignored. Each triple is counted once.

Return the number of triples. The answer can be larger than a 32-bit integer.

## Constraints

- `2 <= s.length <= 5000`
- `s` contains only lowercase English letters
