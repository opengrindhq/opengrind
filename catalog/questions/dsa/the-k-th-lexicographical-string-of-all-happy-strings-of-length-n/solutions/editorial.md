## List every valid string, then index into the list

Build every valid string of length `n` one letter at a time. Try `a`, then `b`, then `c` at each position, and skip a letter that matches the one before it. A depth-first search that tries the letters in this order finds the strings already sorted, so no sorting is needed. Return the entry at position `k`, or the empty string if the list is shorter than `k`.

There are at most 3 × 2^(n-1) = 1,536 strings at these limits, each of length at most 10. The work is O(n × 2^n) time and the list takes the same order of space. That is fine for these limits.

## Count the strings in each group and skip whole groups

Group the valid strings by their first letter. Each first letter starts a group of 2^(n-1) strings, because every later position has exactly two allowed letters. So `k` can pick the first letter directly, with `(k - 1) // 2^(n-1)`, and the position inside that group is the remainder.

After the first letter, repeat the same step. The two letters that differ from the previous one are in alphabetical order, and each one starts a group of 2^(remaining) strings. Pick the group with the same division, and keep the remainder for the next position.

On the example `n = 3`, `k = 7`: `k - 1 = 6`. The group size is 4, so `6 // 4 = 1`, which is `b`, and the remainder is 2. The letters after `b` are `a` and `c`, each with groups of size 2. `2 // 2 = 1`, which is `c`, and the remainder is 0. The letters after `c` are `a` and `b`, and `0 // 1 = 0`, which is `a`. The answer is `bca`.

This takes O(n) time and O(n) space.
