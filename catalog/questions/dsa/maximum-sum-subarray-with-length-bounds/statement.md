Days are numbered from 0. Each day has a `profit` value. A positive value is a gain and a negative value is a loss.

Choose one run of consecutive days. The run must contain at least `low` days and at most `high` days, counting both ends. Return the largest total profit of any run that meets this rule.

A run is a block of neighbouring days, so it cannot skip a day. A valid run always exists, because `low` and `high` both fit inside the list.

## Constraints

- `1 <= low <= high <= profit.length`
- `1 <= profit.length <= 2000`
- `-100000 <= profit[i] <= 100000`
