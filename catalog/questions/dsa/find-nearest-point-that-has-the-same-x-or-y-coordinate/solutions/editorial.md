## Linear scan for minimum distance

A point `[px, py]` is valid if it lies along the vertical line `px == x` or horizontal line `py == y`. For any valid point, its Manhattan distance to `(x, y)` is `|px - x| + |py - y|`. If the point shares the x-coordinate, this simplifies to `|py - y|`; if it shares the y-coordinate, it simplifies to `|px - x|`.

We iterate through `points` keeping track of the minimum distance seen so far and the index of that point. Because we only update our tracked index when a strictly smaller distance is found (`dist < best_dist`), any tie naturally preserves the earlier (smaller) index. If no valid points are encountered throughout the pass, we return `-1`.

On the first example, with `x = 2, y = 5` and `points = [[5, 1], [2, 8], [2, 3], [7, 5], [6, 2]]`:

| Index `i` | Point | Valid? | Distance | Best distance | Best index |
|---|---|---|---|---|---|
| 0 | [5, 1] | No | — | `∞` | -1 |
| 1 | [2, 8] | Yes (`px == 2`) | `abs(2-2) + abs(8-5) = 3` | 3 | 1 |
| 2 | [2, 3] | Yes (`px == 2`) | `abs(2-2) + abs(3-5) = 2` | 2 | 2 |
| 3 | [7, 5] | Yes (`py == 5`) | `abs(7-2) + abs(5-5) = 5` | 2 | 2 |
| 4 | [6, 2] | No | — | 2 | 2 |

The closest valid point is at index 2 with distance 2.

### Complexity

- **Time:** `O(n)`, where `n` is the number of points. We evaluate each point in constant time.
- **Space:** `O(1)` auxiliary space, using only variables for the smallest distance and best index.
