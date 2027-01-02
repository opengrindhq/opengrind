You are given a string `s` of lowercase letters and a string `colors` of 26 characters, each `B` or `W`. `colors` gives every letter of the alphabet a colour: `colors[0]` is the colour of `a`, `colors[1]` of `b`, and so on up to `colors[25]` for `z`.

You may swap two neighbouring characters of `s` if their letters have different colours. You may make as many swaps as you like, or none.

Return the lexicographically smallest string you can reach: the one that would come first in a dictionary.

The picture shows the fourth example, with each letter's colour below it.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100000`
- `s` contains only the letters `a` to `z`.
- `colors` has length 26 and contains only `B` and `W`.
