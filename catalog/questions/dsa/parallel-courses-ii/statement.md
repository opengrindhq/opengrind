There are `n` courses, numbered from `1` to `n`. Each pair `[before, after]` in `relations` means that course `before` must be finished before course `after` can start. The pairs never form a loop, so every course can be taken in the end.

In one semester you can take at most `k` courses. You can take a course only if every course that must come before it was finished in an earlier semester.

Return the fewest semesters needed to take all `n` courses.

The picture shows the courses and the limit of example 2.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 15`
- `1 <= k <= n`
- `0 <= relations.length <= n * (n - 1) / 2`
- Each pair is `[before, after]` with `1 <= before, after <= n` and `before != after`
- No pair appears twice, and the pairs form no loop
