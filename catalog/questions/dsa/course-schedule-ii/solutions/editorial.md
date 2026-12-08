## Repeat passes over the courses

Go over the courses again and again. On each pass, take every course whose prerequisites are all taken already. Stop when a full pass takes nothing new. If every course has been taken, that is the answer. If some are left, they need each other in a loop, so return an empty list.

Each pass checks every prerequisite pair for each course, and there can be up to `n` passes, so this is O(n² · m) time with O(n) space. It is correct, but it is too slow for the largest inputs.

## Take the free courses in waves

Count, for each course, how many prerequisites it still waits on. Put every course with a count of zero in a queue. Take the front course, add it to the order, and lower the count of each course that was waiting on it. Any course whose count drops to zero goes into the queue.

Each course enters the queue once and each pair is looked at once, so this is O(n + m) time and O(n + m) space.

On the first example, `num_courses = 3` and `prerequisites = [[0, 2], [2, 1]]`:

| Step | Queue | Taken | What changes |
|---|---|---|---|
| Start | 1 | | course 1 has no prerequisites, so it is free |
| 1 | 2 | 1 | course 2 was waiting only on course 1, so it is free |
| 2 | 0 | 2 | course 0 was waiting only on course 2, so it is free |
| 3 | | 0 | |

The order is `1, 2, 0`. All three courses were taken, so that is the answer. If the queue had run dry early, the answer would be an empty list.
