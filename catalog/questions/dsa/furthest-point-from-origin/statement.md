A walker starts at point `0` on a number line and takes one step for each character of the string `moves`, in order:

- `L` is a step one point to the left.
- `R` is a step one point to the right.
- `_` is a wildcard: a step one point to the left or one point to the right. You choose, separately for each `_`.

<figure data-figure="question"></figure>

Return the greatest distance from `0` at which the walker can finish. Only the finish counts, not points passed on the way. Finishing to the left or to the right of `0` is equally good.

## Constraints

- `1 <= moves.length <= 50`
- `moves` contains only `L`, `R` and `_`
