There are `n` buildings in a row, numbered from 1 to `n`. Each one has a height, a whole number that is never negative.

The row must follow these rules:

- The first building has height 0.
- Two buildings next to each other differ in height by at most 1.

Some buildings have a limit. `restrictions[j] = [id, limit]` means building `id` must be no taller than `limit`. A building is in at most one restriction, and building 1 is in none. The restrictions can come in any order.

Return the tallest height any building can reach in a row that follows every rule.

## Constraints

- `2 <= n <= 10^9`
- `0 <= restrictions.length <= min(n - 1, 10^5)`
- `2 <= id <= n` for each restriction, and no `id` appears twice.
- `0 <= limit <= 10^9`
