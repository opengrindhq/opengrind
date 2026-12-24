## Repeat passes until no finish time changes

Courses that run side by side overlap, so adding up all the times gives too much. What we need is the month each course finishes. The last of those is the answer.

A course starts when the last of its prerequisites ends. So its finish month is the latest finish among its prerequisites, plus its own time. The hard part is that those prerequisites may be waiting too.

The simplest way is to guess low and correct. Give each course its own time as a first finish month. Then read the pairs, and raise a course whenever its prerequisite makes it finish later. Repeat until a whole pass raises nothing.

The picture below does this on the last example. Watch course 5: its first new number is wrong.

<figure data-figure="passes"></figure>

The months only go up, and never past the true ones. When a pass raises nothing, every course fits its prerequisites, so the months are right.

One pass is not enough. A pair can be read before its prerequisite has its final month. On `chain-listed-backwards`, a single pass returns 9, and the answer is 14.

With `n` courses and `m` pairs, there can be `n` passes over all the pairs. A chain of 50,000 courses listed backwards needs 50,000 passes, about 2.5 billion reads. That is O(n × m) time. The finish months take O(n) space.

## Queue the courses that are ready

The passes waste work because they use a finish month that may still rise. If we handle a course only after all its prerequisites, its month is final the first time we work it out.

So count, for each course, the prerequisites not yet finished. A course with a count of zero is free, and it waits in a queue: first in, first out. Beside the count, keep the latest finish seen so far among its prerequisites. That is the earliest month it can start.

Take a course from the queue. Its finish is its start plus its time. Then tell each course that waits for it: lower the count by one, and move the start later if this finish is later. A count that reaches zero joins the queue.

The picture below runs this on the same example. Watch the starts of courses 3 and 5: one moves later, and the other stays.

<figure data-figure="take"></figure>

Handling courses so that each comes after its prerequisites is called a topological sort. Doing it with counts and a queue is Kahn's algorithm. The answer is the longest path through the courses, where each course adds its time.

### Why it works

A course joins the queue only when its last prerequisite has been taken. By then every one of them has passed on its finish, so the start is final. There is no cycle, so every course is reached.

The queue doesn't follow the calendar. In the picture, course 3 is taken before course 4, yet it ends later. That is fine, because each start is kept as the latest finish, whatever order the finishes arrive in.

### The traps

The last prerequisite taken may not be the last to end. Copying its finish, without keeping the larger one, returns 11 on `diamond`. The answer is 12.

Looking only one step back also fails. On `two-hop`, the times are 5, 1 and 5 in a row. Course 3 waits for course 2, and course 2 waits for course 1. Adding just the time of course 2 gives 6, and the answer is 11.

### Cost

Each course is taken once, and each pair is read once to build the lists and once to pass on a finish. That is O(n + m) time. The lists, the counts, the starts and the queue take O(n + m) space.
