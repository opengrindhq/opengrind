Workers and bikes stand on a grid of points. A point is given by two whole numbers: its column `x` and its row `y`.

Count `n` workers and `m` bikes, where `n` is at most `m`. Each worker must get a bike of its own, so no bike serves two workers. Measure the distance between a worker and a bike as the Manhattan distance, meaning the difference in `x` plus the difference in `y`, each taken as a positive number.

Return the least total distance, summed over all the workers, across every way of making such an assignment.

## Constraints

- `1 <= n <= m <= 10`
- Each worker and each bike is a pair `[x, y]` with `0 <= x < 1000` and `0 <= y < 1000`
- No two points are the same, whether they are workers or bikes
