You walk along a row of buildings, numbered from 0. Building `i` is `heights[i]` metres tall. You start on building 0 and always move to the next building on the right.

<figure data-figure="question"></figure>

Moving to a building of the same height or lower is free. Moving to a taller one is a climb, and you pay for each climb in one of two ways:

- **One ladder.** It covers a climb of any height, but only one climb.
- **Bricks.** A climb of `d` metres costs exactly `d` bricks.

You can't split one climb between a ladder and bricks. You also can't skip a climb: if you can't pay for it, you stop where you are.

You have `bricks` bricks and `ladders` ladders. Return the index of the furthest building you can reach if you spend them as well as possible.

## Constraints

- `1 <= heights.length <= 10^5`
- `1 <= heights[i] <= 10^6`
- `0 <= bricks <= 10^9`
- `0 <= ladders <= heights.length`
