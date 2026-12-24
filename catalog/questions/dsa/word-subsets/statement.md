You are given two lists of lowercase words, `words1` and `words2`.

A word `b` is a part of a word `a` when `a` has at least as many copies of each letter as `b` has. The order of the letters doesn't matter. For example, `ee` is a part of `tee`, but not of `tea`, which has only one `e`.

A word from `words1` is complete when every word in `words2`, taken by itself, is a part of it. Return all the complete words from `words1`, in any order. If there are none, return an empty list.

The picture shows the lists of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words1.length, words2.length <= 10^4`
- `1 <= words1[i].length, words2[i].length <= 10`
- `words1[i]` and `words2[i]` consist only of lowercase English letters.
- No word appears twice in `words1`. A word may appear more than once in `words2`.
