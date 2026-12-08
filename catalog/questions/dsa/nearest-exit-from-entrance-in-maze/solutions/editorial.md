## Try every route

A route from the entrance that never steps on the same cell twice is a candidate. Walk all of them, and keep the shortest one that ends on a border cell other than the entrance. That is correct, since the best exit is reached by one of these routes.

The trouble is the count. On an open grid the number of such routes grows exponentially with the number of empty cells, so this approach cannot finish at the limits. It is useful only as a first idea, to see what the question asks.

## Explore in rings from the entrance

Visit the cells in rings: first every cell one step from the entrance, then every cell two steps away, and so on. Use a queue to keep that order. Mark a cell as seen the moment it is added, so no cell is queued twice.

The first exit taken off the queue is the nearest one, because the queue gives cells in order of distance. Each cell is queued at most once, so this takes O(m × n) time and O(m × n) space.

Take `maze = [["+", ".", "+", "+"], [".", ".", ".", "+"], ["+", "+", ".", "+"], ["+", "+", "+", "+"]]` with the entrance at `[1, 1]`. The first ring is the cell above, `(0, 1)`, and the cell to the left, `(1, 0)`. Both are on the border, so both are exits one step away. The answer is `1`.

The entrance is never returned, even when it lies on the border. It is at distance `0`, so the check requires at least one step.
