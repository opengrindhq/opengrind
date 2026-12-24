## Check every course again, each semester

There is no limit on how many courses fit in a semester. So courses only cost time when one has to wait for another. The hard part is telling which semester each course can go in.

Draw each pair as an arrow, from the course that comes first to the one that waits. A course can be taken once every arrow into it comes from a course finished in an earlier semester.

The simplest way is to act the semesters out. Check every course left against the pairs, take all that can go, and count one semester. Repeat until every course is finished.

The picture below does this on the fourth example, one semester at each step. Watch the last column of the table: those courses were checked and got nowhere.

<figure data-figure="rescan"></figure>

The count is right, because the rule itself is checked every time. If a semester takes nothing, the next one would find the same thing, so we return -1.

But course 6 was checked four times to be taken once. On a line of 10,000 courses, each semester takes one course and checks all the rest. That is about 50 million checks, and each check reads through the pairs. With `n` courses and `m` pairs, it is O(n² × m) time. The lists of courses take O(n) space.

## Count what each course still waits on

A course left behind can change from "wait" to "go" only when one of its prerequisites is taken. So a course that is taken should tell the courses waiting on it, and nobody else needs a check.

For each course, count the prerequisites not taken yet. That is the number of arrows into it. When a course is taken, each arrow that leaves it lowers one count. A count of zero means the course is free.

Each semester takes everything that is free when it begins. A course that becomes free during a semester goes on the list for the next one. Its last prerequisite is only being taken now.

The picture below runs this on the same example. Watch course 5: course 2 is taken in semester 1, but course 3 is not. So 5 waits until semester 3.

<figure data-figure="semesters"></figure>

This is a topological sort done one layer at a time. Working from counts like these is called Kahn's algorithm.

### Why no plan is shorter

We take every course in the first semester it is allowed in. No plan can take any course sooner, so no plan can finish sooner.

You can see it in the arrows too. In the example, 2 → 3 → 5 → 6 is a chain of four courses, and each needs a semester of its own. The answer is always the number of courses on the longest chain, when there is no loop.

### The traps

Courses in a loop are never free, but the others are still taken. In the picture below, courses 1 and 2 need each other, while 3 and 4 fill two semesters.

<figure data-figure="stuck"></figure>

The semester count is 2 at the end, and returning it is wrong. So the code also counts the courses taken. Two is fewer than four, so the answer is -1.

A course left over always means a loop. It waits on another course left over, which waits on another. There are only so many courses, so following those waits must come back to one you have seen.

The other slip is taking a course when its first prerequisite finishes, not its last. On the fourth example, that puts course 5 in semester 2 and returns 3, but the answer is 4.

### Cost

Each course is taken at most once, and each arrow lowers a count at most once. That is O(n + m) time. The counts and the lists of arrows take O(n + m) space.
