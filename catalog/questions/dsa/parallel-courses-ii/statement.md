There are `n` courses, numbered from 1 to `n`. Some pairs say that one course has to be finished before another. A pair is written `[before, after]`, which means course `before` comes first. The pairs never form a loop, so every course can eventually be taken.

A semester can hold at most `k` courses. A course may go into a semester only when every course that must come before it was finished in an earlier semester.

Return the fewest semesters that let you take all `n` courses.

## Constraints

- `1 <= n <= 15`
- `1 <= k <= n`
- `0 <= relations.length <= n * (n - 1) / 2`
- Each `relations[i]` is a pair `[before, after]` with `1 <= before, after <= n` and `before != after`
- No pair appears twice, and the pairs form no loop
