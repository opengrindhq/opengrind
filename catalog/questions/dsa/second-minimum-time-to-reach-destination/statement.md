A city has `n` intersections, numbered 1 to `n`. Two-way roads join some pairs of intersections. Crossing any road in either direction takes `time` minutes.

Every intersection has a traffic light, and all the lights change together. Each light is green for `change` minutes, then red for `change` minutes, then green again, and so on. At minute 0 every light has just turned green.

You start at intersection 1 at minute 0. You can reach an intersection at any moment. You can leave an intersection only while its light is green. If you arrive while its light is red, you wait until it turns green. If you arrive while it is already green, you leave straight away. Routes may repeat roads and may pass through any intersection, including 1 and `n`.

A journey is any route from intersection 1 to intersection `n`. Its time is the minute at which it reaches `n` at the end.

With `n`, `edges`, `time` and `change` as input, report the second minimum of the times of all journeys. The second minimum is the smallest value that is strictly larger than the smallest value in the set. For example, in the set 4, 7, 7, 9 the second minimum is 7.

## Constraints

- `2 <= n <= 10^4`
- `n - 1 <= edges.length <= min(2 * 10^4, n * (n - 1) / 2)`
- `edges[i] = [u, v]` with `1 <= u, v <= n` and `u != v`
- No road appears twice, and every intersection can be reached from every other.
- `1 <= time, change <= 10^3`
