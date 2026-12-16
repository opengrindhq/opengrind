## Search from every course

One course is easy to check: look at what it needs. The hard part is a loop, where several courses wait on each other and none of them can go first.

Draw each pair as an arrow, from the course that comes first to the course that needs it. Now a loop is something you can walk. Start at a course, follow the arrows, and see whether you come back to it.

So search from every course in turn. The code keeps a set of the courses it has seen, so a search never goes round a loop for ever.

The picture below does this on the fourth example, one starting course at each step. Watch the table on the right.

<figure data-figure="search"></figure>

The first four searches never come back to their start. The fifth starts at 4, goes through 5 and 6, and returns to 4. No order can work, so the answer is false.

The next picture runs the same search on the first example, where no search comes back. Every course has been tried, so the answer is true.

<figure data-figure="no-loop"></figure>

This is correct, because every loop is made of courses that can reach themselves. But look at how often the first table repeats the same courses. Each search may walk the whole graph again. With V courses and E pairs, that is O(V × (V + E)) time, about 14 million steps at the largest size. It passes here, but it grows fast. The space is O(V + E).

## Take free courses off a queue

Searching asks every course about loops. Instead, do what a student would do: take any course that is free now, and see which courses that frees.

For each course, count the courses it still waits on. A count of zero means it is free. When you take a course, every course that needed it waits on one fewer. A course whose count reaches zero becomes free too.

The picture below runs this on the same example. Each step takes one free course and crosses off the arrows that leave it. Watch the counts: course 2 needs both of its arrows gone, and course 4 never gets to zero.

<figure data-figure="take"></figure>

Four of the seven courses get taken. Courses 4, 5 and 6 are left, so the answer is false. On the first example, the same steps take all four courses, so the answer is true.

### Why the count is enough

A course is taken only after everything it needs, so the order of taking is a real order. If all the courses are taken, we have found one.

If some are left, each of them waits on another one that is left. Follow those waits back from course to course. There are only so many courses, so you must reach one twice, and that is a loop.

This order is called a topological sort, and taking the free courses one by one is Kahn's algorithm. People usually keep the free courses in a queue. The code takes the last one in its list, which is just as good, because a free course stays free until you take it.

### The trap

Two arrows that meet are not a loop. In `prerequisites = [[1, 0], [2, 0], [3, 1], [3, 2]]`, courses 1 and 2 both need course 0, and course 3 needs both of them. Going back from 3, you reach course 0 twice. A check that calls this a loop returns false, but 0, 1, 2, 3 is a fine order.

### Cost

Each course is taken at most once, and each arrow is crossed off at most once. That is O(V + E) time. The counts and the lists of arrows take O(V + E) space.
