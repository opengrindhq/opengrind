Your course list has `num_courses` courses, numbered from 0 to `num_courses - 1`. Some courses must be finished before others can start. Each pair `[a, b]` in `prerequisites` means course `b` must be finished before course `a` can start.

Return an order that takes every course, with each course after all of its prerequisites. If several orders work, any one of them is accepted. If no order can take every course, because some courses need each other in a loop, return an empty list.

## Constraints

- `1 <= num_courses <= 2000`
- `0 <= len(prerequisites) <= num_courses * (num_courses - 1)`
- Each pair has two entries, `a` and `b`, with `0 <= a, b < num_courses`
- `a != b`
- All the pairs are distinct
