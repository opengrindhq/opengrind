You have two integers, `num1` and `num2`. One move picks an exponent `i` from 0 to 60, then subtracts `2^i + num2` from `num1`.

<figure data-figure="question"></figure>

Different moves may pick the same exponent. `num1` may go below zero along the way.

Return the fewest moves that bring `num1` to exactly 0, or -1 when no number of moves can.

## Constraints

- `1 <= num1 <= 10^9`
- `-10^9 <= num2 <= 10^9`
