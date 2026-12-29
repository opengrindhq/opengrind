You are given two strings, `initial` and `target`, of the same length. Each holds one empty slot, written `_`. Every other character is the letter `a` or `b`.

One move does one of these:

- **Slide.** The slot swaps places with the letter next to it.
- **Jump.** The slot swaps places with the letter two places away. This is allowed only if that letter differs from the one between them, which stays where it is.

<figure data-figure="question"></figure>

Return the fewest moves that turn `initial` into `target`, or `-1` if it can't be done. If the two are already the same, return `0`.

## Constraints

- `1 <= initial.length == target.length <= 12`
- Each string has exactly one `_`, and every other character is `a` or `b`.
- The two strings may hold different numbers of `a` and `b`.
