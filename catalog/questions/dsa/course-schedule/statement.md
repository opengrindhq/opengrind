There are `num_courses` courses, numbered from 0 to `num_courses - 1`. Some courses need others to be finished first. Each pair `[a, b]` in `prerequisites` means course `a` can only be taken after course `b` is done.

A pair may name the same course on both sides. Such a course needs itself finished first, so it can never be taken.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

Return `true` if every course can be taken in some order, and `false` otherwise.

## Constraints

- `1 <= num_courses <= 2000`
- `0 <= prerequisites.length <= 5000`
- `prerequisites[i].length == 2`
- `0 <= a, b < num_courses` for each pair `[a, b]`
- All the pairs in `prerequisites` are different.
