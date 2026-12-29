Marbles sit on positions along a line. `positions` gives the starting position of each marble. It is in no particular order, and several marbles can share a position.

`sources` and `targets` have the same length and list the moves to make, in order. Each step makes one move: step `i` takes every marble on `sources[i]` to `targets[i]`. The source always holds at least one marble when its step happens. The target may already hold marbles, and it can be the same position as the source.

<figure data-figure="question"></figure>

After the last step, return the positions that hold at least one marble. List them in increasing order, each position once.

## Constraints

- `1 <= positions.length <= 10^5`
- `1 <= sources.length == targets.length <= 10^5`
- `1 <= positions[i], sources[i], targets[i] <= 10^9`
