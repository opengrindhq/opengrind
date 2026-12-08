You are given a string `s` made only of the characters `a` and `b`.

You may delete any number of characters, and the rest keep their order. The string is balanced when there is no pair of positions `i < j` where `s[i]` is `b` and `s[j]` is `a`. In other words, every remaining `a` comes before every remaining `b`.

Return the fewest characters you must delete to make `s` balanced.

## Constraints

- `1 <= s.length <= 10^5`
- `s[i]` is `a` or `b`.
