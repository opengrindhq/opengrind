You are given n points on a flat plane. Point i sits at x-coordinate `xs[i]` and y-coordinate `ys[i]`. Two points may share a position.

Choose an axis-aligned rectangle, meaning its sides are parallel to the axes. Its left and right sides sit at x-values `left <= right`, and its bottom and top sides sit at y-values `bottom <= top`. Width and height may be zero. A point counts if it lies inside the rectangle or on its edge.

The perimeter of the rectangle is 2 times (width plus height). It must be at most `perimeter`.

Return the largest number of points that one such rectangle can contain.

## Constraints

- `1 <= n <= 100`, where `n` is the length of `xs`, and `ys` has the same length
- `-10^4 <= xs[i], ys[i] <= 10^4`
- `1 <= perimeter <= 10^4`
