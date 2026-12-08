There are `n` robots on a number line, numbered `1` to `n` in the order they are given. Robot `i` starts at `positions[i]` with `healths[i]` health, and moves in the direction `directions[i]`: `L` means left and `R` means right. All robots move at the same speed.

When two robots reach the same point they collide. The robot with the lower health is removed, and the other loses one health. If both have the same health, both are removed. A robot that survives keeps moving in its own direction.

Once no more collisions can happen, return the health of each robot still standing, in the order the robots were given. If no robot survives, return an empty list.

The positions are not given in order along the line.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `positions`, `healths` and `directions`.
- `1 <= positions[i], healths[i] <= 10^9`
- All values in `positions` are distinct.
- `directions[i]` is `L` or `R`.
