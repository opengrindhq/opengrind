There are `num_courses` courses, numbered from `0` to `num_courses - 1`. Each pair `[a, b]` in `prerequisites` means course `a` must be finished before course `b` can start.

This carries along a chain: if `a` must come before `b`, and `b` before `c`, then `a` must come before `c`.

Each query `[u, v]` asks whether course `u` must be finished before course `v`, directly or through a chain. Return a list of booleans, one for each query, in the same order as `queries`.

The picture shows the third example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= num_courses <= 100`
- `0 <= prerequisites.length <= num_courses * (num_courses - 1) / 2`, so the list can be empty.
- Each pair in `prerequisites` is `[a, b]`, two different valid course numbers. No pair appears twice.
- The prerequisites never form a cycle.
- `1 <= queries.length <= 10^4`
- Each query is `[u, v]`, two different valid course numbers.
