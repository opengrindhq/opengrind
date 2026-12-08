## Breadth-first search between consecutive trees

Because every tree must be cut down in strictly ascending order of height, the target destinations cannot be chosen freely. Their sequence is completely fixed: first find all cells with tree heights greater than 1, and sort their coordinates by height.

Once the visit order is fixed, the problem decomposes into finding the shortest walkable path between consecutive points on an unweighted grid. Starting from `(0, 0)`:
1. Identify the location of the next shortest tree.
2. Run a standard breadth-first search from the current position to that tree, treating cells with `0` as impassable obstacles while allowing any cell with open ground or trees to be traversed.
3. If the search reaches the target, add the path length to the running total and update the current position. If the search finishes without reaching the target, the tree is cut off by obstacles, so return `-1`.

### Walkthrough

Consider `forest = [[1, 1, 2], [0, 0, 3], [5, 1, 4]]`:

1. Collecting and sorting all trees yields: height 2 at `(0, 2)`, height 3 at `(1, 2)`, height 4 at `(2, 2)`, and height 5 at `(2, 0)`.
2. Start at `(0, 0)`. BFS to `(0, 2)` moves `(0, 0) -> (0, 1) -> (0, 2)`, taking 2 steps.
3. From `(0, 2)`, BFS to `(1, 2)` steps down directly, taking 1 step.
4. From `(1, 2)`, BFS to `(2, 2)` steps down directly, taking 1 step.
5. From `(2, 2)`, BFS to `(2, 0)` moves `(2, 2) -> (2, 1) -> (2, 0)`, taking 2 steps.

Summing all legs gives `2 + 1 + 1 + 2 = 6` steps in total.

### Complexity

- **Time:** `O(T * m * n)`, where `m` and `n` are grid dimensions and `T <= m * n` is the number of trees. Sorting the trees takes `O(T log T)`. Each of the `T` legs runs a breadth-first search taking `O(m * n)` time.
- **Space:** `O(m * n)` to hold the visited grid and queue during each search.
