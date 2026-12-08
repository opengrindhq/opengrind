For a non-empty string `s`, let `f(s)` be how many times the alphabetically smallest letter in `s` appears. For example, if the smallest letter in `"xxyz"` is `x` and it appears twice, then `f("xxyz") = 2`.

You are given two lists of strings, `queries` and `words`. For each query, count how many words `W` in `words` have `f(W)` greater than `f(query)`.

Return these counts as a list, one per query, in the same order as `queries`.

## Constraints

- `1 <= queries.length <= 2000`
- `1 <= words.length <= 2000`
- `1 <= queries[i].length, words[i].length <= 10`
- Every string is made of lowercase English letters.
