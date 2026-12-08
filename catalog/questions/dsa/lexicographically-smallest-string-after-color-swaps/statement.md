You have a string `s` of lowercase letters and a string `colors` of 26 characters. The letter `a` has colour `colors[0]`, `b` has `colors[1]`, and so on up to `z` with `colors[25]`. Each colour is `B` or `W`.

You may swap two neighbouring characters of `s` only when their letters have different colours. You may do this as many times as you like.

Return the lexicographically smallest string you can reach.

## Constraints

- `1 <= s.length <= 100000`
- `s` contains only the letters `a` to `z`
- `colors` has length 26 and contains only `B` and `W`
