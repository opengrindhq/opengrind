A convex polygon has `n` corners, numbered clockwise from 0. Corner `i` carries the whole number `values[i]`.

You cut the polygon into triangles by drawing diagonals that never cross each other. Every triangle's three corners must be corners of the polygon. Any full cutting leaves exactly `n - 2` triangles.

The score of one triangle is the product of the three numbers at its corners. The score of a cutting is the sum of the scores of its triangles.

Return the smallest score that any cutting of the polygon can reach.

## Constraints

- `3 <= values.length <= 50`
- `1 <= values[i] <= 100`
