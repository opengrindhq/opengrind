A regular polygon has `n` corners, numbered `0` to `n - 1` going clockwise. Each corner holds one monkey.

<figure data-figure="question"></figure>

All the monkeys move at the same moment. Each one steps to a corner next to its own, either clockwise or anticlockwise. No monkey may stay still.

A collision happens when:

- two or more monkeys end on the same corner, or
- two monkeys cross the same edge in opposite directions.

Return the number of movement patterns with at least one collision. Two patterns are different if at least one monkey goes a different way. The count can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `3 <= n <= 10^9`
