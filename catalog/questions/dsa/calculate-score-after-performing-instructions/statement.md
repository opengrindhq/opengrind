You are given two arrays of the same length. `instructions` holds the words `"add"` and `"jump"`, and `values` holds integers.

A run starts at index 0 with a score of 0. At index `i`:

- `"add"` adds `values[i]` to the score, and the run moves to index `i + 1`.
- `"jump"` moves the run to index `i + values[i]`. The score does not change.

<figure data-figure="question"></figure>

The run ends when it would move outside the arrays, before the first index or past the last. It also ends when it would run an index a second time; that index does not run again.

Return the score when the run ends.

## Constraints

- `1 <= instructions.length <= 10^5`
- `instructions.length == values.length`
- Each entry of `instructions` is `"add"` or `"jump"`
- `-1000 <= values[i] <= 1000`
