## Check every pair

Take each pair of points `i < j` whose x values are at most `k` apart. Compute `y_i + y_j + (x_j - x_i)` and keep the largest. Because the x values increase, `|x_i - x_j|` is just `x_j - x_i`. The check is correct, but with 100,000 points there are billions of pairs: O(n²) time, O(1) space.

## Keep the best earlier point in a queue

The value of a pair splits into two parts: `(y_i - x_i)` depends only on the earlier point, and `(y_j + x_j)` depends only on the later one. So for each later point `j`, we want the earlier point `i` with the largest `y_i - x_i` that is still within `k` of `x_j`.

Walk the points from left to right and keep a queue of earlier points, ordered so that their `y - x` scores fall from front to back.

- To handle distance, drop points from the front while they are more than `k` behind `x_j`. Since x only grows, a dropped point never comes back.
- The front point is the best partner, so the value for `j` is `front score + y_j + x_j`.
- Before adding `j`, drop points from the back whose score is no more than `j`'s score. `j` is nearer and scores at least as well, so those points can never win again.

On the first example, `points = [[0, 1], [4, 2], [5, -3], [9, 6]]` with `k = 5`, the scores `y - x` are 1, -2, -8, -3.

| Current point | Drop from front (too far) | Front point | Value | Best |
|---|---|---|---|---|
| (0, 1) | none | none | none | none |
| (4, 2) | none | (0, 1) | 1 + 2 + 4 = 7 | 7 |
| (5, -3) | none | (0, 1) | 1 - 3 + 5 = 3 | 7 |
| (9, 6) | (0, 1) | (4, 2) | -2 + 6 + 9 = 13 | 13 |

Each point enters and leaves the queue at most once, so the time is O(n) and the space is O(n).

A heap of earlier points also works, in O(n log n), by discarding out-of-range points from its top when they appear there.
