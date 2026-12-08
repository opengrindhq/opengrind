Several magnets are placed in a straight line at distinct positions, given in increasing order. Magnet `i` sits at `positions[i]` on the x-axis.

Every magnet pushes every other magnet away with a force equal to 1 divided by the distance between them. So a point between two magnets feels a push to the right from the magnets on its left, and a push to the left from the magnets on its right.

An equilibrium point is a point on the x-axis where those two pushes are equal, so the net force is zero. Return the x-coordinates of all equilibrium points in increasing order. There is one between each pair of neighbouring magnets, so the answer has `positions.length - 1` values. Each value is accepted if it is within 0.001 of the true point.

## Constraints

- `2 <= positions.length <= 100`
- `0 <= positions[i] <= 10^4`
- `positions` is strictly increasing
