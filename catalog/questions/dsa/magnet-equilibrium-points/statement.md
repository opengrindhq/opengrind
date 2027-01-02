Magnets stand on a straight line. Magnet `i` is at `positions[i]`, and the positions are given in increasing order, with no two the same.

Every magnet pushes away from itself. At a point `d` away from a magnet, its push is `1 / d`. So at a point between two magnets, every magnet on the left pushes right, and every magnet on the right pushes left.

An equilibrium point is a point where the pushes from the left add up to the same amount as the pushes from the right. There is exactly one between each pair of neighbouring magnets, and none outside them.

<figure data-figure="question"></figure>

Return the positions of all the equilibrium points in increasing order, `positions.length - 1` values in all. Each value is accepted if it is within 0.001 of the true point.

## Constraints

- `2 <= positions.length <= 100`
- `0 <= positions[i] <= 10^4`
- `positions` is strictly increasing
