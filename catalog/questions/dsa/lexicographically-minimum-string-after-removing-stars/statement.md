You are given a string `s` made of lowercase letters and `*` characters. Repeat the following while a star is still present: find the leftmost star, delete it, and delete the smallest letter that lies to its left. If several copies of that smallest letter lie to the left, you may delete any one of them.

Return the lexicographically smallest string that is left once no star remains.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters and `*`.
- Every star has at least one letter to its left that can still be deleted, so the process always finishes.
