You get a string `s` in which every letter that appears, appears exactly twice. You also get a list `distance` of 26 integers, one for each letter of the alphabet: index 0 is for `a`, index 1 for `b`, and so on up to index 25 for `z`.

For each letter in `s`, count the letters strictly between its two copies. The string is well-spaced when every count equals that letter's entry in `distance`. Ignore the entries of letters that don't appear in `s`.

<figure data-figure="question"></figure>

Return `true` if `s` is well-spaced, otherwise return `false`.

## Constraints

- `2 <= s.length <= 52`
- `s` has only lowercase English letters, and each letter in it appears exactly twice
- `distance.length == 26`
- `0 <= distance[i] <= 50`
