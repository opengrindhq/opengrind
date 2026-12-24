A robot stands on the origin, `(0, 0)`, of an endless grid, facing north. North is +Y, east is +X, south is -Y and west is -X.

It carries out `instructions` one letter at a time. Each letter is one of these:

- `G`: go one step in the direction it faces.
- `L`: turn 90 degrees to the left, without moving.
- `R`: turn 90 degrees to the right, without moving.

After the last letter, the robot starts again from the first, keeping its place and the way it faces. It repeats this forever.

<figure data-figure="question"></figure>

Return `true` if some circle holds every place the robot will ever reach. Return `false` if it goes further and further away.

## Constraints

- `1 <= instructions.length <= 100`
- Each letter of `instructions` is `G`, `L` or `R`.
