You have a circular list of integers `code`, of length `n`, and an integer key `k`. The last position is followed by the first.

Build a new list of length `n`. The sign of `k` decides entry `i`:

- If `k > 0`, it is the total of the `k` numbers after position `i`.
- If `k < 0`, it is the total of the `|k|` numbers before position `i`.
- If `k == 0`, it is `0`.

Every total uses the original numbers in `code`, never the new entries. Return the new list.

<figure data-figure="question"></figure>

## Constraints

- `n == code.length`
- `1 <= n <= 100`
- `1 <= code[i] <= 100`
- `-(n - 1) <= k <= n - 1`
