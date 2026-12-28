You are given a string `s` made only of the characters `0` and `1`.

<figure data-figure="question"></figure>

Every second, every `01` pair in the string turns into `10`. All the swaps of one second happen together, on the string as it stood when that second began. Two `01` pairs never share a character, so the swaps never clash.

This goes on until no `01` is left. Return how many seconds it takes. If `s` has no `01` to begin with, return 0.

## Constraints

- `1 <= s.length <= 1000`
- `s[i]` is `0` or `1`.
