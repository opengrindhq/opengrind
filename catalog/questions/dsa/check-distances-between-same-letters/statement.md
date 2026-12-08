You get a lowercase string `s` in which every letter appears exactly twice. You also get a list `distance` of 26 numbers. The entry at index 0 belongs to `a`, index 1 to `b`, and so on up to `z` at index 25.

For each letter in `s`, count the letters that sit strictly between its two copies. The string is well-spaced when every one of those counts equals that letter's entry in `distance`. Entries for letters that don't appear in `s` are ignored.

Return `true` if `s` is well-spaced, otherwise return `false`.

## Constraints

- `2 <= s.length <= 52`
- `s` has only lowercase English letters, and each letter in it appears exactly twice
- `distance.length == 26`
- `0 <= distance[i] <= 50`
