Given two integers `x` and `y`, the coordinates of a point on an XY plane, say where the point lies.

Answer with one of these strings:

- `1st Quadrant` when `x` and `y` are both above zero
- `2nd Quadrant` when `x` is below zero and `y` is above zero
- `3rd Quadrant` when `x` and `y` are both below zero
- `4th Quadrant` when `x` is above zero and `y` is below zero
- `x axis` when `y` is zero and `x` is not
- `y axis` when `x` is zero and `y` is not
- `Origin` when both are zero

## Constraints

- `-10^4 <= x <= 10^4`
- `-10^4 <= y <= 10^4`
