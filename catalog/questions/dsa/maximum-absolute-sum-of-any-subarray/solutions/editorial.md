## Add up every run

A run can win in two ways. Its sum can be far above zero, or far below. So a negative number may spoil one run and make another one the best.

The simplest way is to try every run. Fix a start, then stretch the run to the right, adding one number at a time. Keep the largest absolute value seen.

The picture below does this on `[3, -4, -2, 1]`. Each cell of the grid is one run: its row is the start, its column the end. Watch the best sum, in green. It moves to a sum below zero.

<figure data-figure="every-run"></figure>

It is correct, because no run is skipped. But 100,000 numbers have about 5 billion runs. That is O(n²) time and O(1) space, which is too slow.

## Highest running total minus lowest

Each row of the grid added up the same numbers again. Let's add them only once.

Start at 0 and add the numbers one by one, noting the total after each. These are the running totals, also called prefix sums. Drawn as a line, they go up and down.

Now take any run. The line has one height just before the run and another just after it. The run's numbers are all that changed it. So **the run's sum is the second total minus the first**.

The picture below takes the runs in the same order as before. Watch the blue box: its height is how far the line rises or falls over the run.

<figure data-figure="as-gaps"></figure>

So we don't need the runs at all. The largest absolute sum is the widest gap between any two points of the line. That is the distance from its top to its bottom.

One pass finds both. Keep the running `total`, and the `highest` and `lowest` totals so far. The answer is the `gap` between those two.

The picture below walks the same list. Each step moves the green line, the orange line, or neither.

<figure data-figure="walk"></figure>

### Why it is correct

Every run is the change between two totals, and both lie between `lowest` and `highest`. So no run can be further from zero than the gap.

The gap itself is always reached by a run: the numbers between the top point and the bottom point. If the top came first, that run's sum is negative. If the bottom came first, it is positive. The absolute value is the same, so the order doesn't matter. When every number is 0, the line is flat and the answer is 0.

### The zero before the first number

A run that begins at the first number starts from a total of 0. That 0 is a point of the line too, so `highest` and `lowest` must both start at 0.

The picture below starts them at the first number's total instead, on `[-2, -7, -1]`. The best run is the whole list, and this version can't see its start.

<figure data-figure="no-zero"></figure>

It returns 8, but the answer is 10.

### Looking on one side only

Another near miss keeps only the largest sum of a run, as in the maximum subarray question. On `[-3, -5]` that misses the run of both numbers, which sums to -8.

You can fix it by running Kadane's algorithm twice: once for the largest sum and once for the smallest. That is correct, with the same cost. The running total needs less code.

### Cost

Each number takes one addition, two comparisons and one subtraction, so this is O(n) time. Only four numbers are kept, so it is O(1) space.
