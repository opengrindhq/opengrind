You are given a list of strings `strs`. A string `t` is a subsequence of a string `s` when you can get `t` by deleting some letters of `s`, or none, and keeping the rest in order. So every string is a subsequence of itself.

A string is uncommon when it is a subsequence of exactly one entry of `strs`. Entries are counted by position, so two equal entries count as two. An uncommon string need not be an entry itself.

Return the length of the longest uncommon string. If there is none, return `-1`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= strs.length <= 50`
- `1 <= strs[i].length <= 10`
- Every `strs[i]` consists of lowercase English letters.
