You get two strings, `s1` and `s2`, of the same length `n`.

In one move, you pick either string and two positions `i < j` in it, where `j - i` is even. You swap the letters at those two positions. You may make any number of moves, including none, on either string.

Return `true` if the two strings can be made equal, and `false` if they can't.

In the picture below, the arrow joins two positions of `s1` that one move can swap.

<figure data-figure="question"></figure>

## Constraints

- `s1.length == s2.length == n`
- `1 <= n <= 10^5`
- `s1` and `s2` contain only lowercase English letters
