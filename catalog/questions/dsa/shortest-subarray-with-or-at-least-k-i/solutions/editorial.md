## Extend from each start

You can see at once whether a run is good. What you can't see is where the shortest good run starts.

The simplest way is to take every run and OR its values from nothing. That reads the same values again and again. A run of ten values repeats all the work of the run of nine before it.

Two facts save that work. The first is that a longer run needs only one more OR. If the run so far has OR `value`, taking in the next number gives `value | nums[end]`.

The second is the insight: **taking in a number never removes a one from the OR.** So as a run grows from a fixed start, its OR never falls. The first end where it reaches `k` gives the shortest good run from that start. Every later end is good too, but longer.

So fix a start, walk right, and stop at the first good run. The picture below does this on `nums = [2, 1, 4, 2, 1]` with `k = 6`. Watch the OR row: within one walk it only gains ones.

<figure data-figure="grow"></figure>

The first walk finds a run of length 3, but we can't return it. A later start may do better, and here the third start does. So keep the shortest length found, and try every start.

The next picture shows the same walks, one start a step. The grid has a cell for every run: its row is the start, its column the end.

<figure data-figure="every-start"></figure>

### Why nothing is missed

Every run belongs to one start, so it sits in one row of the grid. In that row, each run before the stop was checked and is too low. Each run after it is longer than a good one. So every row gives its shortest good run, and we keep the smallest over all rows.

If a walk reaches the end of the list and is still too low, no run from that start is good. If that happens for every start, `best` is still `-1`.

### The traps

The tempting shortcut is to keep one run and drop values from its left end. For that you must take a value back out of the OR, and XOR looks like the way. The picture below tries it on `[0, 1, 3]` with `k = 3`.

<figure data-figure="xor-out"></figure>

OR has no undo. When two values share a one, dropping one of them must leave it in place, and XOR clears it. Starting the OR again at each start avoids the problem.

Starting again is a step you can forget. If `value` is set to 0 only once, before both loops, the second walk on `[2, 1, 4, 2, 1]` begins with the first walk's 7. It calls the single 1 good and returns 1 instead of 2.

The last trap is to ask the OR for every binary one that `k` has. The task only says "at least `k`", as numbers. On `[4, 1, 2]` with `k = 3`, the 4 alone is good, though it shares no ones with 3.

### Cost

A walk from each of `n` starts takes in at most `n` values, so the time is O(n²). For 50 values that is at most 1,275 steps, which is nothing. We store only a few numbers, so the space is O(1).

A list of 200,000 values would need more: one run that moves both its ends. To drop a value safely, it would count how many values in the run have a one in each binary column.
