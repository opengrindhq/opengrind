A town allotment marks each planting spot with a stake. Each row of `plot_stakes` is one stake, and `grid_x` and `grid_y` give the spot it sits on. Several stakes can sit on the same spot. Neither column is ever NULL.

The mirror of a spot (x, y) is the spot (y, x). Two different spots are a mirror pair when each is the mirror of the other. A spot with x equal to y is its own mirror.

Return one row for each mirror pair of spots where stakes sit on both spots. Name the spot with the smaller x as the first spot, so that (x, y) comes first and (y, x) second when x is less than y. Each pair is returned once, however many stakes sit on either spot.

A spot with x equal to y is returned by itself, with the same spot as first and second, but only when at least two stakes sit on it. One stake on such a spot is not a pair.

If there are no pairs, return no rows.

## Output

Four columns: `first_x`, `first_y`, `second_x`, `second_y`. One row for each pair, in ascending order of `first_x`, then `first_y`. Each pair appears once.
