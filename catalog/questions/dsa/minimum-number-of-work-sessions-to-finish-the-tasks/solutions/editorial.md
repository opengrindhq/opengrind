## Best state for every set of tasks

It is easy to fill one session well. The hard part is that a good fit now can waste room that a later task needs.

A quick rule is to take the longest task first and keep one session open. The picture below runs it on four tasks, with sessions of 6 hours. Watch the room left in session 1.

<figure data-figure="longest-first"></figure>

The rule needs 3 sessions where 2 are enough. We could keep every session open, and put each task in the first one with room. That fails too. With tasks of 3, 3, 2, 2, 2 and 2 hours and sessions of 7, it puts the two threes together and wastes an hour. It needs 3 sessions. Two sessions of 3, 2 and 2 hours hold everything.

So we have to try the choices. One way is to try every order of the tasks, opening a new session whenever the next task doesn't fit. Some order gives the best plan. But 14 tasks have 14! orders, about 87 billion.

### Only the latest session matters

Many orders finish the same tasks. From then on, they all have the same tasks left. What can still differ is the number of sessions, and the hours already in the latest one. The picture below finishes A and B in both orders, then adds C.

<figure data-figure="two-orders"></figure>

So for each set of finished tasks, we keep one pair: the sessions used, then the hours in the latest session. Two pairs for the same set compare like this:

- **Fewer sessions wins.** The plan that is ahead can open an empty session now. That makes the counts equal, and no session has more room than an empty one.
- **With equal sessions, fewer hours wins.** Any task that fits in the fuller session also fits in the emptier one.

### Fill in the sets from left to right

Start with nothing finished: one session, holding 0 hours. From each set, add each task that isn't in it. The task joins the latest session if it fits. Otherwise it opens a new one.

The picture below has a column for each set of the same three tasks. Watch the columns that are reached twice.

<figure data-figure="finished-sets"></figure>

The answer is the session count in the last column, where every task is finished.

### A number for each set

Give each task one bit of a number: 1 for A, 2 for B, 4 for C, then 8, 16 and so on. A set is the sum of its bits, so A and C make 5. The pairs then fit in a list indexed by that number. The columns in the picture are in this order, from 0 to 7.

A number used this way is called a bitmask. Working out the best answer for each one, from smaller sets to larger, is bitmask dynamic programming.

### Why nothing is missed

Adding a task always makes the number larger. So when we start from a set, every way into it has been tried, and its pair is final.

Now take a best plan for some set, and the last task in its latest session. Without that task, the plan covers a smaller set, and our pair for that set is at least as good. The code adds the task to that pair, so it finds a result as good as the plan.

The comparison is the easy part to get wrong. Keeping whichever pair came first gives 3 instead of 2 on the six tasks above.

### Cost

There are `2^n` sets, and from each we try at most `n` tasks. That is O(2^n × n) time, about 230,000 steps for 14 tasks. The list holds one pair for each set, so it takes O(2^n) space.
