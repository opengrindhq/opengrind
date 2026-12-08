The `n` courses are numbered from `1` to `n`. Each pair `[a, b]` in `relations` means course `a` must be finished before course `b` can start.

Each semester you may take as many courses as you like, provided every prerequisite of each one was finished in an earlier semester. Courses taken in the same semester never depend on each other.

Return the fewest semesters that finish all the courses, or `-1` if that cannot happen.

## Constraints

- `1 <= n <= 10^4`
- `1 <= relations.length <= 10^4`
- Each pair is `[a, b]` with `1 <= a, b <= n` and `a != b`
