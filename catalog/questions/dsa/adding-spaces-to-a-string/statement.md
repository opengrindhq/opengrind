You are given a string `s` and a strictly increasing list of positions `spaces`. Each position names a character of `s` by its index, counted in the original string. Put one space directly before each of those characters, then return the new string.

A position of 0 places a space before the first character. Positions always refer to the original string, not to the string as it grows.

## Constraints

- `1 <= s.length <= 3 * 10^5`
- `1 <= spaces.length <= 3 * 10^5`
- `0 <= spaces[i] <= s.length - 1`
- `s` consists only of lowercase and uppercase English letters.
- The values in `spaces` are strictly increasing.
