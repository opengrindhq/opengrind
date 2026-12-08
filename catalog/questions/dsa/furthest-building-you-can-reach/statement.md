You walk along a row of buildings, numbered from 0. Building `i` is `heights[i]` metres tall. You start on building 0 and move one building at a time to the right.

Moving to a building that is not taller than the one you stand on costs nothing. Moving to a taller building is a climb, and you must pay for it in one of two ways:

- Use one ladder. A ladder covers a climb of any height, but one ladder covers one climb only.
- Use bricks. A climb of `d` metres costs exactly `d` bricks.

You cannot split one climb between a ladder and bricks, and you cannot skip a climb you cannot pay for.

You have `bricks` bricks and `ladders` ladders. Spend them as well as you can, and return the index of the furthest building you can reach.

## Constraints

- `1 <= heights.length <= 10^5`
- `1 <= heights[i] <= 10^6`
- `0 <= bricks <= 10^9`
- `0 <= ladders <= heights.length`
