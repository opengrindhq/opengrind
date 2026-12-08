A regular polygon has `n` corners, numbered `0` to `n - 1` going clockwise. Each corner holds exactly one monkey. At the same moment, every monkey steps to one of the two corners next to its own, either clockwise or anticlockwise. No monkey may stay still.

A collision happens when two or more monkeys end on the same corner, or when two monkeys cross the same edge in opposite directions.

Count the movement patterns that contain at least one collision. Two patterns differ if some monkey picks a different direction. The count can be very large, so report it modulo `10^9 + 7`.

## Constraints

- `3 <= n <= 10^9`
