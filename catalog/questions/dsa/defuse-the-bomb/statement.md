You have a circular list `code` of length `n` and a signed key `k`. Build a new list of the same length. Every entry is computed from the original `code`, and all entries are worked out from it at once:

- If `k > 0`, entry `i` is the sum of the next `k` entries after position `i`.
- If `k < 0`, entry `i` is the sum of the previous `|k|` entries before position `i`.
- If `k == 0`, entry `i` is `0`.

The list is circular. After the last position comes the first, and before the first comes the last.

Return the new list.

## Constraints

- `n == code.length`
- `1 <= n <= 100`
- `1 <= code[i] <= 100`
- `-(n - 1) <= k <= n - 1`
