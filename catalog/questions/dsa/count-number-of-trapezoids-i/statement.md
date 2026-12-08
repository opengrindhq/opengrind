Given a list of points on a flat plane, count the sets of four distinct points that form a horizontal trapezoid. Two of the four points must share one y-coordinate, and the other two must share a different y-coordinate. Four such points always form a convex quadrilateral with two horizontal sides, so each qualifying set counts once.

Return the count modulo 1,000,000,007.

## Constraints

- `4 <= points.length <= 10^5`
- `points[i].length == 2`
- `-10^8 <= points[i][0], points[i][1] <= 10^8`
- All points are distinct.
