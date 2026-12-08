You get a string `word` made only of digits, and a positive integer `m`.

Look at every prefix of `word`, from the first digit up to the whole string. Read each prefix as a whole number. Build an answer list of the same length as `word`, where entry `i` (the first entry is `i = 0`) is 1 when the prefix ending at position `i` is a multiple of `m`, and 0 otherwise. A leading zero adds no value to a number.

Return the answer list.

## Constraints

- `1 <= word.length <= 10^5`
- `word` has only digits, from `0` to `9`
- `1 <= m <= 10^9`
