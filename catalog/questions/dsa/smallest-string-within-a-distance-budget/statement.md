Think of the letters `a` to `z` written in a loop, so `z` sits next to `a`. The distance between two letters is the number of steps between them the shorter way round the loop. For example, the distance from `a` to `z` is `1`, and the distance from `a` to `n` is `13`.

The distance between two strings of the same length is the sum of the letter distances, position by position.

You may change any letters of `s`, as many times as you like. Return the lexicographically smallest string `t` you can reach so that the distance between `s` and `t` is at most `k`.

## Constraints

- `1 <= s.length <= 100`
- `0 <= k <= 2000`
- `s` consists only of lowercase English letters.
