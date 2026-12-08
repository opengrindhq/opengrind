## Add the larger gap of each leg

Take the points in order. Each pair of neighbours makes a leg. For a leg, look at the gap in x and the gap in y, both as absolute values.

A diagonal step moves one unit in x and one unit in y in the same second. So the smaller gap can be closed along the way, for free. The leg is finished when the larger gap is closed, and that takes exactly that many seconds. The time for one leg is the larger of the two gaps.

Add the time for every leg. The points are visited in order, so the legs cannot be merged.

Walk through the third example, `points = [[-3, 4], [1, -2], [-1, -1], [4, 4]]`:

| Leg | From | To | Gap in x | Gap in y | Seconds |
|---|---|---|---|---|---|
| 1 | (-3, 4) | (1, -2) | 4 | 6 | 6 |
| 2 | (1, -2) | (-1, -1) | 2 | 1 | 2 |
| 3 | (-1, -1) | (4, 4) | 5 | 5 | 5 |

The total is 6 + 2 + 5 = 13.

The loop looks at each pair of neighbours once, so the time is O(n). It keeps only a running total, so the space is O(1).
