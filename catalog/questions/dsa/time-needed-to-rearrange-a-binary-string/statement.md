You get a string `s` made only of the characters `0` and `1`. Every second, every `01` pair in the string is swapped to `10`, and all the swaps in that second happen at once, using the string as it was at the start of the second. Two `01` pairs never share a character, so the swaps never clash.

Keep going until the string has no `01` left. Return how many seconds the process took. If the string has no `01` to begin with, the answer is 0.

## Constraints

- `1 <= s.length <= 1000`
- `s[i]` is `0` or `1`.
