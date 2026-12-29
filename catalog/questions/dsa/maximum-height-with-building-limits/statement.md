There are `n` buildings in a row, numbered from 1 to `n`. Each has a height, a whole number that is never negative.

The row must follow these rules:

- Building 1 has height 0.
- Two buildings next to each other differ in height by at most 1.
- Some buildings have a limit. `restrictions[j] = [id, limit]` means building `id` is at most `limit` tall.

A building has at most one limit, and building 1 has none. The limits can come in any order.

Return the tallest height any building can have in a row that follows every rule.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^9`
- `0 <= restrictions.length <= min(n - 1, 10^5)`
- `2 <= id <= n` for each restriction, and no `id` appears twice.
- `0 <= limit <= 10^9`
