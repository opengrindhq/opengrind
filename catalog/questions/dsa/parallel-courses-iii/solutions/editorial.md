## Repeat passes until no finish time changes

Give each course its own time as its first finish month. Then go through the prerequisite pairs. Whenever a course can finish later by way of its prerequisite, raise its finish month. Keep making passes until a whole pass changes nothing. The latest finish month is the answer.

Each pass lengthens every chain by one link, so it works, but it can need as many passes as the longest chain has courses. With m pairs that is O(n × m) time in the worst case. The pairs are read in whatever order they come, so a chain listed backwards costs one link per pass.

## Queue the courses that are ready

Count the unfinished prerequisites of each course, and put the courses with none in a queue. Pop a course. Its start is the latest finish of its prerequisites, which is already final, so its finish is that start plus its time. Push that finish onto each course waiting on it, and queue any course whose count reaches zero.

This is O(n + m) time and O(n + m) space. Each pair is read once, and each course is queued once.

Walk through the first example, with 4 courses, pairs 1 then 2, 1 then 3, 2 then 4 and 3 then 4, and times 2, 3, 1, 4:

| Course popped | Start (latest prerequisite finish) | Finish | Waiting courses updated |
|---|---|---|---|
| 1 | 0 | 2 | course 2 gets 2, course 3 gets 2 |
| 2 | 2 | 5 | course 4 gets 5, one prerequisite left |
| 3 | 2 | 3 | course 4 gets max(5, 3) = 5, now ready |
| 4 | 5 | 9 | none |

The latest finish is 9.
