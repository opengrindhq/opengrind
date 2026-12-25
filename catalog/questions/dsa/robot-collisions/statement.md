There are `n` robots on a number line, listed in no particular order. For robot `i`:

- `positions[i]` is where it starts. No two robots start at the same place.
- `healths[i]` is its health.
- `directions[i]` is the way it moves: `L` for left, `R` for right.

All robots start together, move at the same speed and never turn round.

When two robots reach the same point, they collide:

- If one has less health, it is removed. The other loses one health and keeps moving.
- If their healths are equal, both are removed.

Once no more collisions can happen, return the healths of the robots that are left, in the order the robots were given. If none are left, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `positions`, `healths` and `directions`.
- `1 <= positions[i], healths[i] <= 10^9`
- All values in `positions` are distinct.
- `directions[i]` is `L` or `R`.
