You are given a list `words` of lowercase words, indexed from 0. The same word may appear more than once.

Count the pairs of indices `(i, j)` with `i < j` where `words[j]` both starts and ends with `words[i]`. The two places may overlap: `nanan` starts and ends with `nan`. Two equal words count too, because a word starts and ends with itself.

<figure data-figure="question"></figure>

Return the number of pairs. It can be larger than a 32-bit integer holds.

## Constraints

- `1 <= words.length <= 10^5`
- `1 <= words[i].length <= 10^5`
- The total length of all words is at most `5 * 10^5`.
- Each word uses only lowercase English letters.
