Each row of `plot_stakes` is one stake in a town plot. `grid_x` and `grid_y` give the spot it stands on, and are never NULL. Several stakes can stand on the same spot.

The mirror of the spot (x, y) is the spot (y, x). List every mirror pair, once each:

- When x and y differ, the spots (x, y) and (y, x) are a pair if each holds at least one stake. The spot with the smaller x comes first.
- When x equals y, the spot is its own mirror. It is a pair with itself only if it holds at least two stakes. The same spot is then both first and second.

If there are no pairs, return no rows.

## Output

Four columns: `first_x`, `first_y`, `second_x`, `second_y`. One row for each pair, in ascending order of `first_x`, then `first_y`.
