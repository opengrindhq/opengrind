You are given a word `s` and a whole number `k`.

Call a string `t` ideal when both of these hold:

- `t` can be made from `s` by deleting some letters, without reordering the letters that remain.
- In `t`, any two letters that stand next to each other are at most `k` places apart in the alphabet.

The alphabet does not wrap around. The letters `a` and `z` are 25 places apart, not 1.

Return the length of the longest ideal string.

## Constraints

- `1 <= s.length <= 10^5`
- `0 <= k <= 25`
- Every character of `s` is a letter from `a` to `z`.
