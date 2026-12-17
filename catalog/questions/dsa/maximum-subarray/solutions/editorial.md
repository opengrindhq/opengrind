## Try every run

A negative number lowers a run's total, but it can also join two good stretches. So we can't tell at a glance where the best run starts or ends.

The simplest way is to try them all. Fix a start, then stretch the run to the right. Each new number is added to the total so far, so no run is added up from scratch. Keep the largest total seen.

The picture below does this on a short list, `[2, -2, -1, 4]`. Each cell of the grid is one run: its row is the start, its column the end. Each step adds one number and writes one total.

<figure data-figure="every-run"></figure>

It is correct, because no run is skipped. But 100,000 numbers have about 5 billion runs. That is O(n²) time and O(1) space, which is too slow. We need a way to rule out many runs without adding them up.

## Keep the best run ending here

The grid was filled by rows, one start at a time. Look at one column instead: all the runs that end at the same number. Only the best of them can be the answer. Can we find it without adding up the whole column?

The picture below compares two runs that end at the same 3. Watch what the later numbers do to each.

<figure data-figure="same-tail"></figure>

Both runs gain the same numbers from here on. So the one that is ahead now stays ahead, and the other can be dropped for good. All that separates them is the part in front. If it totals less than zero, start fresh. If it totals more than zero, carry on. At exactly zero they are level, and either will do.

That leaves one run to keep as we walk. Call its total `current`. At each number there are only two candidates: `extended = current + nums[i]`, or `nums[i]` alone. The larger becomes the new `current`, and `best` remembers the largest `current` so far.

The picture below walks the first example, one column at a time. Each step adds up one sum, then crosses out the losing start in this column and every later one. Watch the 3 at place 2, where the old run is dropped.

<figure data-figure="walk"></figure>

This is Kadane's algorithm.

### Why nothing is missed

Every run ends at some number, and `current` was the best total ending there. So the largest `current` is the largest total of all. A start is crossed out only when another start is at least as good for every later end.

Notice the first step. The run 2, -4 totals -2, and we still keep it, because -4 alone is worse. We drop it one step later, when it would pull the 3 down.

The picture below walks `[2, -2, -1, 4]`, where the front part cancels out. At the -1 the two runs are level for good, so dropping either one loses nothing.

<figure data-figure="level"></figure>

### When every number is negative

A tempting version resets the total to 0 whenever it drops below zero. But 0 is the total of no numbers, and a run needs at least one. On `[-5, -2, -9, -2, -4]` that version returns 0, but the answer is -2.

The picture below walks that list. Every old run is below zero, so every step starts fresh. Both `current` and `best` begin at the first number, not at 0.

<figure data-figure="below-zero"></figure>

### Cost

Each number takes one addition and two comparisons, so this is O(n) time. Only `current` and `best` are kept, so it is O(1) space.
