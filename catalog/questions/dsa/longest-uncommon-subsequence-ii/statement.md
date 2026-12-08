You are given a list of strings `strs`. A string `t` is a subsequence of a string `s` when `t` can be obtained from `s` by deleting some of its letters, keeping the rest in their original order. Every string is a subsequence of itself.

Call a string `t` uncommon for this list when it is a subsequence of exactly one entry of `strs`. Entries are counted by position, so two equal entries count as two. An uncommon string must therefore be a subsequence of one entry and of no other.

Return the length of the longest uncommon string. If no uncommon string exists, return `-1`.

## Constraints

- `2 <= strs.length <= 50`
- `1 <= strs[i].length <= 10`
- Every `strs[i]` consists of lowercase English letters.
