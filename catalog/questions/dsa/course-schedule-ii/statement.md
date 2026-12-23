There are `num_courses` courses, numbered from `0` to `num_courses - 1`. Each pair `[a, b]` in `prerequisites` means course `b` must be finished before course `a` can start.

Return an order that takes every course once, with each course after all of its prerequisites. If several orders work, return any one of them. If no order works, return an empty list.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num_courses <= 2000`
- `0 <= len(prerequisites) <= num_courses * (num_courses - 1)`, so the list can be empty.
- `0 <= a, b < num_courses` and `a != b` for each pair `[a, b]`
- No pair appears twice.
