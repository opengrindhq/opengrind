You are given a list `words` of lowercase strings, indexed from 0.

A word `a` is a prefix-and-suffix of a word `b` when `a` is both the start and the end of `b`. For example, `nan` is a prefix-and-suffix of `nanan`, but `nab` is not. A word counts as a prefix-and-suffix of itself.

Count the index pairs `(i, j)` with `i < j` for which `words[i]` is a prefix-and-suffix of `words[j]`. Return that count.

## Constraints

- `1 <= words.length <= 10^5`
- `1 <= words[i].length <= 10^5`
- The total length of all words is at most `5 * 10^5`.
- Each word uses only lowercase English letters.
