You are given two lists of integers, `xs` and `ys`, of the same length. Point `i` is at (`xs[i]`, `ys[i]`).

<figure data-figure="question"></figure>

Count the squares whose four corners are all among these points. A square may be tilted, so its sides need not run along the axes. Two squares may share corners, and each one counts. Return the count, or 0 if there are none.

## Constraints

- `1 <= xs.length == ys.length <= 500`
- `-1000 <= xs[i], ys[i] <= 1000`
- All points are different.
