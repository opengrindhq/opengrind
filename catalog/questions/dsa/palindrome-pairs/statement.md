You get a list `words` of lowercase words, all different. One of them may be the empty word.

Two different positions `i` and `j` are a palindrome pair when `words[i]` followed directly by `words[j]` reads the same forwards and backwards. Order matters: `[i, j]` and `[j, i]` are separate pairs, and each counts only if its own joined text works.

<figure data-figure="question"></figure>

Return every palindrome pair as `[i, j]`, each one once, in any order. If there are none, return an empty list.

Your solution must run in O(n · m²) time, where `n` is the number of words and `m` is the length of the longest one.

## Constraints

- `1 <= words.length <= 5000`
- `0 <= words[i].length <= 300`
- Each word uses only the lowercase letters `a` to `z`.
- All the words are different.
