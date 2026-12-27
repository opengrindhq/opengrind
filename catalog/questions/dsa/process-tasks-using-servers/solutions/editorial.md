## Scan every server for every task

The rule for picking a server is easy. The hard part is knowing which servers are free, because a task may have to wait before it starts.

Tasks leave the queue in the order they joined. So we can place them one at a time. By a task's turn, every task ahead of it already has a server and a finish time.

That means we need no queue at all, only the second each server is free again. For each task:

1. Find the start. It is the arrival second, or the first finish if every server is busy.
2. Look at every server that is free by then. Take the lightest, and the lower index on a tie.
3. That server is now busy until the start plus the task's length.

The picture below runs this on the fourth example. Each row of the timetable is a server. Watch the marked column: we check all the servers in it, for every task.

<figure data-figure="scan"></figure>

This is correct, but it does the same looking again and again. With `n` servers and `m` tasks it takes O(n × m) time and O(n) space. For 200,000 of each, that is 40 billion looks.

## Two heaps and a clock

Most of that looking is wasted. We only ever ask two questions:

- Among the free servers, which is lightest?
- Among the busy servers, which finishes first?

Each question wants the smallest item of a group. A min-heap keeps its smallest item on top, and adds or removes one in O(log n). So keep two: the free servers by weight then index, and the busy servers by finish time.

A clock, `now`, holds the second the current task starts. For each task:

1. Move the clock up to the arrival, unless it is already later.
2. If no server is free, move it to the first finish.
3. Every busy server that has finished by `now` joins the free heap.
4. The top of the free heap takes the task. It joins the busy heap with the finish time `now` plus the task's length.

The picture below runs this on the same example. Watch the clock when task 4 arrives and every server is busy.

<figure data-figure="clock"></figure>

### Why it is correct

The clock never goes back, so no task starts before the one ahead of it. While every server is busy, nothing can start before the first finish. So jumping there skips no choice.

Step 3 runs before any choice is made. So every server that is free at `now` is in the free heap, and its top is the server the rule asks for. At second 6 in the example, servers 0 and 1 finish together. Both must be back before we pick. A version that takes the first finisher it sees gives task 4 to server 0, but server 1 is lighter.

### Counting from the wrong second

A task that waited starts late, so it also ends late. The picture below counts its end from the arrival instead.

<figure data-figure="no-wait"></figure>

The code believes server 1 is done at 7, but it works until 9. So task 6 lands on a server that is still busy.

### Cost

Filling the free heap takes at most O(n log n). Each task moves one server into the busy heap, and that server comes back at most once. That is a few heap steps for each task, so the total is O((n + m) log n) time. The two heaps hold each server once, so they take O(n) space.
