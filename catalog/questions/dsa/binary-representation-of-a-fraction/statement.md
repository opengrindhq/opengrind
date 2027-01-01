Given a number `n` with `0 <= n < 1`, write it in binary and return the text.

The answer starts with `0.`, followed by the binary digits after the point. The first digit is worth 1/2, the next 1/4, then 1/8, and so on. The places with a `1` must add up to exactly `n`.

- Leave off trailing zeros.
- If `n` is 0, return `0`.
- The whole answer, including the `0.` at the front, may be at most 32 characters long. If `n` can't be written exactly in that space, return `ERROR`.

<figure data-figure="question"></figure>

The value to convert is the exact value of the double `n`.

## Constraints

- `0 <= n < 1`
- `n` is a double.
