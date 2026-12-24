## Try every run

A run may go past the last number and carry on at the first. So a run can start anywhere, and the end of the list doesn't stop it.

The simplest way is to try them all. Fix a start, then add one number at a time, going round the ring. Stop after `n` numbers, because no number may be used twice. Keep the largest total seen.

The picture below does this on `[4, -3, 1, -5, 3, 2]`, one start at a time. Each cell of the grid is one run: its row is the start, its column the end. Watch the orange cells, the runs that wrap. The best run is one of them.

<figure data-figure="every-run"></figure>

It is correct, because no run is skipped. But 30,000 starts with 30,000 lengths each make 900 million sums. That is O(n²) time and O(1) space, which is too slow.

## Best straight run, and the rest of the ring

Split the runs into two kinds: those that go straight, and those that wrap. We find the best of each kind and take the larger.

A straight run never crosses the join, so the ring doesn't matter to it. The picture below reads `[4, -3, 1, -5, 3, 2]` as a plain list. At each number there are two choices: join the run before, or start fresh. Keep the larger total, and remember the largest so far.

<figure data-figure="largest"></figure>

This is Kadane's algorithm. It is safe to keep one run per number. Two runs that end together gain the same later numbers, so the one ahead stays ahead.

### The runs that wrap

A run that wraps is in two pieces, one at each end of the list. That looks hard to scan for. The picture below looks at what the run leaves out instead.

<figure data-figure="rest-of-ring"></figure>

The numbers left out are one straight run. So the run that wraps totals the whole ring minus that run. To make it as large as possible, cut out the smallest run.

Finding the smallest run is the same scan with the smaller total kept each time. The picture below runs it, and adds up the ring on the way. At the last step, the smallest run is cut out.

<figure data-figure="smallest"></figure>

The ring totals 2 and the smallest run totals -7. The rest totals 2 − (−7) = 9, which beats the best straight run, 5.

### When every number is negative

One case breaks this. The picture below runs it on `[-2, -5, -1, -3]` and always takes the larger of the two results.

<figure data-figure="nothing-left"></figure>

It returns 0, the total of no numbers. The answer is -1. So if the best straight run is below zero, every number is negative, and the code returns that best straight run.

### Why nothing is missed

Every run goes straight or wraps. The first scan covers the straight ones. A run that wraps leaves out a straight run, or nothing at all if it holds the whole ring. The whole ring is also the straight run from the first number to the last, so the first scan has it.

The smallest run may touch an end of the list. Then the rest doesn't wrap, but it is still a real run. If the smallest run is the whole ring, the rest counts as 0. That wins only when every number is negative, the case the code returns early.

### Cost

Each number takes a few additions and comparisons, all in one pass, so this is O(n) time. Only five totals are kept, so it is O(1) space.
