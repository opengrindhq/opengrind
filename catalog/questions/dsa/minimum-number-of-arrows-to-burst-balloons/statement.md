Balloons are painted on a flat wall, each one a horizontal span. Balloon `i` covers every point from `points[i][0]` to `points[i][1]`, and both ends count.

An arrow is shot straight up from one point on the wall. It bursts every balloon whose span contains that point. The arrow keeps flying, so one arrow can burst several balloons. You may shoot as many arrows as you need.

Return the fewest arrows that burst every balloon.

## Constraints

- `1 <= points.length <= 10^5`
- `points[i].length == 2`
- `-2^31 <= points[i][0] < points[i][1] <= 2^31 - 1`
