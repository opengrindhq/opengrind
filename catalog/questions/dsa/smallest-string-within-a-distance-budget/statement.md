Think of the letters `a` to `z` written in a loop, so `z` sits next to `a`. The distance between two letters is the number of steps between them, going the shorter way round. For example, `a` and `z` are `1` apart, and `a` and `n` are `13` apart.

The distance between two strings of the same length is the sum of the distances between their letters, position by position.

Given a string `s` and an integer `k`, you may change any letters of `s` to other lowercase letters. The new string must be at distance at most `k` from `s`. Return the smallest string you can make. Smallest means first in dictionary order: at the first position where two strings differ, the one with the earlier letter is smaller.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `0 <= k <= 2000`
- `s` consists only of lowercase English letters.
