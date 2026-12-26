A city has `n` intersections, numbered 1 to `n`. Two-way roads join some pairs of them: `edges[i] = [u, v]` is a road between `u` and `v`. Crossing any road, either way, takes `time` minutes.

Every intersection has a traffic light, and all the lights change together. They turn green at minute 0, stay green for `change` minutes, then red for `change` minutes, then green again, and so on.

You start at intersection 1 at minute 0 and want to end at intersection `n`.

- You can arrive at an intersection at any minute, whatever its light shows.
- You can leave only on green. If the light is red, or turns red at the minute you arrive, you wait until it turns green.
- If the light is green when you arrive, you leave straight away.
- You may use a road more than once, and pass through any intersection more than once, including 1 and `n`.

The time of a walk is the minute it arrives at `n` for the last time. Return the second smallest time over all walks: the smallest time that is strictly larger than the fastest one. If the times were 4, 7, 7 and 9, the answer would be 7.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^4`
- `n - 1 <= edges.length <= min(2 * 10^4, n * (n - 1) / 2)`
- `edges[i].length == 2`
- `1 <= u, v <= n` and `u != v`
- No road appears twice, and every intersection can be reached from every other.
- `1 <= time, change <= 10^3`
