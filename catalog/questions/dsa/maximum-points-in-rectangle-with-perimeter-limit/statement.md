You are given `n` points on a plane. Point `i` is at `(xs[i], ys[i])`. Two points can share a position, and each of them counts.

Place one rectangle with its sides parallel to the axes. Its perimeter, 2 × (width + height), must be at most `perimeter`. The width and the height can be 0.

A point counts if it is inside the rectangle or on its edge.

<figure data-figure="question"></figure>

Return the largest number of points one such rectangle can hold.

## Constraints

- `1 <= n <= 100`, where `n` is the length of `xs`, and `ys` has the same length
- `-10^4 <= xs[i], ys[i] <= 10^4`
- `1 <= perimeter <= 10^4`
- All values are integers
