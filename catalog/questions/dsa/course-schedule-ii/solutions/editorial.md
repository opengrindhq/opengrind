## Repeat passes over the courses

Any course that needs nothing can go first. The hard part is what comes next: a course may need others that need others themselves.

Draw each pair as an arrow, from the course that comes first to the course that needs it. A course can be taken once every arrow into it comes from a course already taken.

The simplest way is to keep trying. Go over the courses in number order and take each one that has all it needs. Then go over the ones left, again and again, until every course is taken.

The picture below does this on the fourth example, one whole pass at each step. Watch the last column of the table: those courses were tried and got nowhere.

<figure data-figure="passes"></figure>

The order is right, because a course is taken only after what it needs. If a whole pass takes nothing, the next pass would find the same thing. So no order works, and we return an empty list.

But a pass can take as little as one course. When course 0 needs 1, course 1 needs 2, and so on up to 1,999, there are 2,000 passes. They read about 1.3 billion pairs. With `n` courses and `m` pairs, that is O(n² × m) time. The space is O(n), for the courses taken and tried.

## Take free courses from a queue

A pass asks every course left whether it is free. But the answer changes only when one of the courses it needs is taken. So taking a course should tell the courses that wait on it, and no others.

For each course, count the courses it still waits on. That is the number of arrows into it. A count of zero means the course is free. When you take a course, each course that needed it waits on one fewer.

The free courses wait in a queue. The picture below runs this on the same example. Watch course 3: it needs both 4 and 5, so it joins the queue only when its second arrow is gone.

<figure data-figure="take"></figure>

This order is called a topological sort, and building it from the counts is Kahn's algorithm.

### Why it works

A course joins the queue only at zero, when everything it needs is already in the order. So each course in the order comes after its prerequisites.

Suppose some courses are never taken. Each of them still waits on another one that was never taken. Follow those waits from course to course. There are only so many courses, so you must meet one twice, and that is a loop. No order can work.

### The trap

A loop doesn't stop the other courses from being taken. In the picture below, courses 1 and 2 need each other, but 0, 4 and 3 are still taken.

<figure data-figure="stuck"></figure>

The code holds `[0, 4, 3]` at the end, and returning that is wrong. Compare its length with `num_courses`: three is fewer than five, so the answer is an empty list.

The other slip is reading a pair backwards. In `[a, b]`, course `b` comes first, so the arrow goes into `a`, and `a` is the one whose count goes up.

### Cost

Each course joins the queue at most once, and each arrow is crossed off at most once. That is O(n + m) time. The counts, the queue and the lists of arrows take O(n + m) space.
