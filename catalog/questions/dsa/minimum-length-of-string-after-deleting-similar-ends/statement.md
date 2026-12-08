You have a string `s` made only of the letters `a`, `b` and `c`. You may repeat the move below as many times as you like, including not at all.

In one move, pick a non-empty prefix of `s` in which every letter is the same, and a non-empty suffix of `s` in which every letter is the same. Both must use the same letter, and they must not share any position. Delete both.

Return the shortest length that `s` can reach.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the letters `a`, `b` and `c`.
