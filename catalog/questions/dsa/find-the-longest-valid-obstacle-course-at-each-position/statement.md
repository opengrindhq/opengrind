You are given `obstacles`, a list of heights. Position `i` holds an obstacle of height `obstacles[i]`.

For each position `i`, build an obstacle course that follows these rules:

- It uses obstacles from positions `0` through `i`, kept in their original order.
- It must include the obstacle at position `i`.
- Every obstacle in the course, except the first, is at least as tall as the obstacle before it.

Return a list whose `i`-th value is the length of the longest course that fits position `i`.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `obstacles`
- `1 <= obstacles[i] <= 10^7`
