A walker starts at point `0` on a number line. The walk is a string `moves` of length `n`, and the character at position `i` sets step `i`:

- `L` means the step must go one point to the left.
- `R` means the step must go one point to the right.
- `_` means the step may go one point to the left or one point to the right, whichever the walker picks.

Choose the direction of every `_` step, then take all the steps in order. Return the greatest distance from `0` that the walker can finish at.

## Constraints

- `1 <= moves.length <= 50`
- `moves` contains only `L`, `R` and `_`
