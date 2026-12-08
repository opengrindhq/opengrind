Each of `n` points sits at a point with integer coordinates. Point `i` is at (`xs[i]`, `ys[i]`) and has weight `num_people[i]`.

Choose any point (x, y) with integer coordinates. The cost of that point is the sum, over all points, of `num_people[i]` times the Manhattan distance from point `i` to (x, y), which is |x - xs[i]| + |y - ys[i]|.

Return the smallest cost that any point (x, y) can give.

## Constraints

- `1 <= n <= 100000`, where `n` is the length of `xs`, `ys` and `num_people`
- `-10000 <= xs[i] <= 10000` and `-10000 <= ys[i] <= 10000`
- `1 <= num_people[i] <= 100`
