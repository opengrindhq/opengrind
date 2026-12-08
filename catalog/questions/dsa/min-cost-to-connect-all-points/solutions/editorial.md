## Grow one group, cheapest link first

Start with one point in the group. For every point still outside the group, keep the cheapest distance to any point inside the group. That is the table.

Each round, pick the outside point with the smallest table entry, add its distance to the total, and move it into the group. Then update the table: for each point still outside, compare its distance to the new point with its current entry, and keep the smaller one. Repeat until every point is in the group.

Why is this right? Any set of joins that links the group to the rest has to use some link from the group to an outside point. The cheapest such link is no dearer than any of them, so adding it is safe. Growing the group this way never builds a loop, because each new point joins by exactly one link.

Each round scans all the points once, and there are n rounds: O(n²) time. The table holds one entry per point: O(n) space.

On the first example, `[[1, 1], [1, 4], [5, 1]]`, starting from `(1, 1)`:

| Step | Point added | Cost | Total |
|---|---|---|---|
| 1 | (1, 1) to start | 0 | 0 |
| 2 | (1, 4) | 3 | 3 |
| 3 | (5, 1) | 4 | 7 |

After step 2, the link from (1, 4) to (5, 1) costs 7, which is more than the 4 already in the table, so the table keeps 4. The answer is 7.
