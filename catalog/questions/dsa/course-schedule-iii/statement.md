A learner has a list of online courses. Course `i` is given as `courses[i] = [duration, lastDay]`. It takes `duration` days in a row, and must be finished on or before day `lastDay`.

She starts on day 1 and takes one course at a time. A course runs without a break once it is started. Finishing exactly on the last day still counts.

She may skip courses, and may take the ones she picks in any order.

Return the largest number of courses she can finish, or 0 if none can be finished.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= courses.length <= 10^4`
- `1 <= duration, lastDay <= 10^4`
