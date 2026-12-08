You are given two lists of lowercase words, `words1` and `words2`. Call a word `b` a part of a word `a` when `a` contains every letter of `b`, and contains each letter at least as many times as `b` does. For example, `ee` is a part of `tee`, but not of `tea`.

A word from `words1` is complete when every word in `words2` is a part of it. Return all the complete words from `words1`, in any order.

## Constraints

- `1 <= words1.length, words2.length <= 10^4`
- `1 <= words1[i].length, words2[i].length <= 10`
- `words1[i]` and `words2[i]` consist only of lowercase English letters.
- All the strings of `words1` are unique.
