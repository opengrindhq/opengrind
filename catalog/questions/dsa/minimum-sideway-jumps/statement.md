A frog crosses a road with three lanes, numbered 1, 2 and 3. The road runs from point 0 to point `n`, and the frog must reach point `n` in any lane. It starts at point 0 in lane 2.

`obstacles` has `n + 1` entries, one for each point from 0 to `n`. `obstacles[i]` is 0 when point `i` is clear. Otherwise it is the number of the lane that has an obstacle at point `i`. Each point has at most one obstacle, and points 0 and `n` are always clear.

From point `i` the frog can move forward to point `i + 1` in its current lane, as long as that lane is clear at point `i + 1`. It can also make a side jump at its current point to any other lane that is clear at that point. Each side jump counts once, whatever the distance between the lanes. A side jump is the only way for the frog to get past an obstacle in its own lane.

Return the fewest side jumps the frog needs to reach point `n` in any lane.

## Constraints

- `obstacles.length == n + 1`
- `1 <= n <= 5 * 10^5`
- `0 <= obstacles[i] <= 3`
- `obstacles[0] == obstacles[n] == 0`
