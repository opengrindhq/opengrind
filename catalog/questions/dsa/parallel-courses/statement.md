There are `n` courses, numbered from `1` to `n`. Each pair `[a, b]` in `relations` means that course `a` must be finished before course `b` can start.

In one semester you may take as many courses as you like. But you can take a course only if all its prerequisites were finished in earlier semesters.

Return the fewest semesters needed to finish all the courses, or `-1` if they can't all be finished.

The picture shows the pairs of example 4 as arrows.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^4`
- `1 <= relations.length <= 10^4`
- Each pair is `[a, b]` with `1 <= a, b <= n` and `a != b`
- The same pair may appear more than once
