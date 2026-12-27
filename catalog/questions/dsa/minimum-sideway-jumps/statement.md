A frog crosses a road with three lanes, numbered 1, 2 and 3. The road runs from point 0 to point `n`. The frog starts at point 0 in lane 2.

`obstacles` has `n + 1` entries, one for each point from 0 to `n`. `obstacles[i]` is 0 when point `i` is clear. Otherwise it is the number of the lane that has an obstacle, drawn as a rock, at point `i`. Points 0 and `n` are always clear.

<figure data-figure="question"></figure>

The frog can move in two ways:

- **Walk forward** from point `i` to point `i + 1` in the same lane, if that lane is clear at point `i + 1`.
- **Make a side jump** at its current point to any other lane that is clear at that point. A jump between lanes 1 and 3 counts as one side jump, even when lane 2 has an obstacle there.

Return the fewest side jumps the frog needs to reach point `n` in any lane.

## Constraints

- `obstacles.length == n + 1`
- `1 <= n <= 5 * 10^5`
- `0 <= obstacles[i] <= 3`
- `obstacles[0] == obstacles[n] == 0`
