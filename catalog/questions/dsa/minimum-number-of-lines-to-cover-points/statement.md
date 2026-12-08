You are given `n` points on a flat plane. Point `i` is at (`points[i][0]`, `points[i][1]`). No two points share the same coordinates.

Return the fewest straight lines that together pass through every point. A line may pass through as many points as lie on it, and a point may be covered by a line that passes through no other point.

## Constraints

- `1 <= points.length <= 10`
- `points[i].length == 2`
- `-10^4 <= points[i][0] <= 10^4` and `-10^4 <= points[i][1] <= 10^4`
- All points are distinct.
