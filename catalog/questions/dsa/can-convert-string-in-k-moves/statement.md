You are given two strings of lowercase letters, `s` and `t`, and a number `k`. You have `k` moves, numbered from 1 to `k`.

In move `i`, pick a position that no earlier move picked and shift its letter forward `i` times, or do nothing. One shift replaces a letter with the next one in the alphabet, and `z` becomes `a`.

Return whether `s` can be turned into `t` using at most `k` moves. A position whose letter already matches `t` needs no move. If `s` and `t` have different lengths, return false.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length, t.length <= 10^5`
- `0 <= k <= 10^9`
- `s` and `t` contain only lowercase English letters.
