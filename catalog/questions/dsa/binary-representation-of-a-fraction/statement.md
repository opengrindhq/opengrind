Given a real number `n` with `0 <= n < 1`, return its binary representation as a fraction.

The answer starts with `0.` and then lists the binary digits after the point, so that those digits add up to exactly `n`. Leave off trailing zeros. If `n` is 0, return `0`.

If `n` cannot be written exactly with the digits that fit, return `ERROR`. The whole answer, including the `0.` at the front, may be at most 32 characters long.

The value to convert is the exact value of the double `n`.

## Constraints

- `0 <= n < 1`
- `n` is a double.
