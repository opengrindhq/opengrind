You are given two strings of lowercase letters, `s` and `t`, and a number `k`. You have `k` moves, numbered from 1 to `k`.

In move `i`, you may pick a position that no earlier move picked, and shift the letter there forward `i` times in the alphabet. Shifting a letter forward once replaces it with the next letter, and `z` wraps around to `a`. In a move you may also do nothing.

Return whether `s` can be turned into `t` using at most `k` moves. A position whose letter already matches `t` needs no move. If `s` and `t` have different lengths, return false.

## Constraints

- `1 <= s.length, t.length <= 10^5`
- `0 <= k <= 10^9`
- `s` and `t` contain only lowercase English letters.
