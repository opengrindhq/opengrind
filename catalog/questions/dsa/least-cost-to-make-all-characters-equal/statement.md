You have a string `s` of length `n`, made only of `0` and `1`. Positions start at 0.

<figure data-figure="question"></figure>

You may use two kinds of operation, as often as you like and in any order:

- Pick an index `i` and flip every character from index 0 to index `i`, both included. It costs `i + 1`.
- Pick an index `i` and flip every character from index `i` to index `n - 1`, both included. It costs `n - i`.

Flipping a character turns `0` into `1`, and `1` into `0`.

Return the least total cost that makes all characters of `s` equal. They may all end as `0` or all as `1`. If they are equal already, the answer is 0.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `s`
- `s` contains only `0` and `1`
- The answer can be larger than a 32-bit integer holds.
