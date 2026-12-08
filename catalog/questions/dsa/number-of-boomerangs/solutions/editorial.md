## Check every triple

Pick a middle point `i`, then two other points `j` and `k` that differ from each other. The triple is a boomerang when `j` and `k` are the same distance from `i`. Try every such triple and count the hits. That is correct, but with 500 points there are about 125 million triples to check: O(n³) time, O(1) space.

## Count equal distances from each middle point

Fix the middle point. Measure the squared distance from it to every other point, and tally how many points share each distance. Squared distances are whole numbers, so two points at the same distance have exactly the same key. No square roots are needed.

Take a group of `m` points at one distance. Any two of them, in either order, make a boomerang with the middle point. That gives `m × (m − 1)` ordered pairs. Add up the groups for every middle point.

On the first example, `points = [[0, 0], [3, 4], [6, 0]]`:

| Middle point | Squared distances to the other two | Groups | Pairs |
|---|---|---|---|
| (0, 0) | 25 and 36 | 1 and 1 | 0 |
| (3, 4) | 25 and 25 | one group of 2 | 2 × 1 = 2 |
| (6, 0) | 36 and 25 | 1 and 1 | 0 |

The total is 2. Each middle point needs one pass over the points, so the work is O(n²) time. The tally holds at most n entries, so the space is O(n).
