A school offers `num_courses` courses, numbered from 0 to `num_courses - 1`. Each pair `[a, b]` in `prerequisites` means course `a` must be finished before course `b` can start. A course can also be needed indirectly: if `a` must come before `b`, and `b` must come before `c`, then `a` must come before `c`.

Each query `[u, v]` asks whether course `u` must be finished before course `v`, directly or indirectly. Return a list of booleans, one per query, in the same order as `queries`.

## Constraints

- `2 <= num_courses <= 100`
- `0 <= prerequisites.length <= num_courses * (num_courses - 1) / 2`
- Each pair in `prerequisites` is `[a, b]` with `a != b`, and no pair appears twice.
- The pairs in `prerequisites` never form a cycle.
- `1 <= queries.length <= 10^4`
- Each query is `[u, v]` with `u != v`, and both numbers are valid course numbers.
