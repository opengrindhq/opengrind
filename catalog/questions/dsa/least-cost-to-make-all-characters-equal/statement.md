You have a string `s` of length `n`, made only of `0` and `1`. Positions start at 0.

You may use two kinds of operation, as often as you like and in any order:

- Pick an index `i`, and flip every character from index 0 up to index `i`, both included. It costs `i + 1`.
- Pick an index `i`, and flip every character from index `i` up to index `n - 1`, both included. It costs `n - i`.

Flipping a character turns `0` into `1`, and `1` into `0`.

Return the least total cost needed to make every character of `s` equal.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `s`
- `s` contains only `0` and `1`
