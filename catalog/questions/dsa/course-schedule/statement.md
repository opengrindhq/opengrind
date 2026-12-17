There are `num_courses` courses, numbered from `0` to `num_courses - 1`. Each pair `[a, b]` in `prerequisites` means you must finish course `b` before you take course `a`.

Return `true` if you can take every course in some order, and `false` if you can't.

The picture shows the fourth example.

<figure data-figure="question"></figure>

A pair can name the same course twice, as in `[1, 1]`. That course needs itself first, so it can never be taken.

## Constraints

- `1 <= num_courses <= 2000`
- `0 <= prerequisites.length <= 5000`, so the list can be empty.
- `0 <= a, b < num_courses` for each pair `[a, b]`
- No pair appears twice.
