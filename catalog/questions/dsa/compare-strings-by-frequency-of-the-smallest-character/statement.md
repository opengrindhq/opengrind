For a string `s`, let `f(s)` be how many times its smallest letter appears. The smallest letter is the one that comes first in the alphabet. For example, the smallest letter in `"xxyz"` is `x`, and it appears twice, so `f("xxyz") = 2`.

You are given two lists of strings, `queries` and `words`. For each query, count the words `w` with `f(w)` strictly greater than `f(query)`. A tie does not count.

<figure data-figure="question"></figure>

Return these numbers as a list, one per query, in the same order as `queries`. Strings can repeat in either list, and every copy of a word counts.

## Constraints

- `1 <= queries.length <= 2000`
- `1 <= words.length <= 2000`
- `1 <= queries[i].length, words[i].length <= 10`
- Every string is made of lowercase English letters.
