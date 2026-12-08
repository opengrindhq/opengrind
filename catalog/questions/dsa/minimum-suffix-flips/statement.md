A binary string `target` has length `n`. You also keep a string `s` of the same length, which starts out made only of zeros.

One operation picks an index `i`, from `0` to `n - 1`, and inverts every bit from position `i` to the end of the string. The bits before `i` stay as they are.

Return the fewest operations that turn `s` into `target`.

## Constraints

- `1 <= target.length <= 10^5`
- `target` contains only the characters `0` and `1`.
