You get `n` points on a map. Point `i` is at (`xs[i]`, `ys[i]`) and has the weight `num_people[i]`. Several points may share a place.

Choose any place (x, y) with integer coordinates. It doesn't have to be one of the points. Point `i` then costs its weight times its Manhattan distance to that place: `num_people[i] * (|xs[i] - x| + |ys[i] - y|)`.

The picture shows the first example, with each point's weight at its place.

<figure data-figure="question"></figure>

Return the smallest total cost, summed over all points, that any place can give.

## Constraints

- `1 <= n <= 100000`, where `n` is the length of `xs`, `ys` and `num_people`
- `-10000 <= xs[i] <= 10000` and `-10000 <= ys[i] <= 10000`
- `1 <= num_people[i] <= 100`
- The answer can be too large for a 32-bit integer.
