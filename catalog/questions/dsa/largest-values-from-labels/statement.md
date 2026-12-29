You have `n` items. Item `i` has a value, `values[i]`, and a label, `labels[i]`. Several items can share a label.

Pick a set of items that follows both rules:

- At most `num_wanted` items are picked in total.
- At most `use_limit` of the picked items share the same label.

<figure data-figure="question"></figure>

Return the largest total value that a valid set can have.

## Constraints

- `values.length == labels.length == n`
- `1 <= n <= 2 * 10^4`
- `0 <= values[i] <= 2 * 10^4`
- `0 <= labels[i] <= 2 * 10^4`
- `1 <= num_wanted <= n`
- `1 <= use_limit <= n`
