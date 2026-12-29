## Sort by end time and fill the latest free seconds

A second with the computer on helps every task whose window contains it. So we want seconds that many windows share. But a task has many seconds to choose from, and its choice changes what the others need.

We could try every on and off pattern and keep the shortest one that works. With 2,000 seconds, that is 2^2000 patterns, far too many. We need a way to settle one task at a time and never go back.

Start with the task whose window ends first. It has to run somewhere in its window, so which seconds should it use? Every other task ends at the same time or later. If another window reaches one second of this one, it also reaches every later second of it. So **the latest seconds are shared by the most windows**, and we lose nothing by taking them.

That gives the whole method:

1. Sort the tasks by end second.
2. For each task, count the seconds in its window that are already on. They count for free.
3. If that is too few, walk back from `end`. Turn on each second that is still off, until the task has enough.

The picture below runs this on the fourth example. Watch the green cells: they were turned on for an earlier row, and a lower row uses them at no cost.

<figure data-figure="fill-late"></figure>

The four tasks need 2 + 3 + 5 + 3 = 13 seconds between them, but sharing brings it down to 5. The last task turns on nothing at all. Settling one item at a time by a fixed rule, and never undoing it, is called a greedy algorithm.

### Why it is correct

Take any plan that works, and look at the task that ends first. Suppose the plan has one of its earlier seconds on and a later one off. The picture below moves that second later.

<figure data-figure="move-later"></figure>

Every window that held the early second runs on past the later one, so no task loses anything. The count stays the same. Repeat this, and the plan has the seconds our method picks for that task.

The same argument then works for the next task, with those seconds already on. So the method always matches a best plan.

### The near miss

Taking the earliest free seconds looks just as reasonable, since the order of the tasks is the same. The picture below runs it on the same example.

<figure data-figure="fill-early"></figure>

It turns on 7 seconds where 5 are enough. The smallest case is `tasks = [[1, 2, 1], [2, 3, 2]]`. The first task takes second 1, and the second still needs both 2 and 3. That makes 3 seconds, but 2 and 3 alone serve both.

### Cost

Let `n` be the number of tasks and `T` the largest end second. Sorting takes O(n log n) time. Each task then looks at each second of its window at most twice: once to count, once to walk back. That is O(n × T) time, about 8 million steps at the limits. Sorting is small beside it, because `log n` is smaller than `T` here.

The space is O(n + T): the sorted copy of the tasks, and one on or off value for each second.
