## Window over the spots, priced both ways

With no limit on steps you would take everything. With a limit, you must choose how far to go each way, and every step you walk back is a step you can't use further out.

### Start with every run

A walk passes every spot between its leftmost and rightmost points. So the spots you collect are always neighbours in the list. Call such a group a run of spots.

The simplest way is to try every run: work out the fewest steps that cover it, and keep the most fruit among the runs that fit in `k`. It is correct. But 100,000 spots make about 5 billion runs. That is O(n²) time, which is too slow.

### What one run costs

To collect a run, you must reach both of its ends. So you go to one end, then walk across to the other. The walk across is the same length either way. Only the trip out differs, so **go to the nearer end first**.

The picture below prices one run of the fourth example both ways. Only one of the two walks fits in 4 steps.

<figure data-figure="two-walks"></figure>

So the cost of a run is the trip to its nearer end, plus the gap between its ends. This also holds when you start outside the run. Then the nearer end is on your way to the far one, and you never turn around.

### One run that moves right

**Adding a spot never makes a run cheaper.** A walk that covers the longer run covers the shorter one too. So once the run from some first spot costs more than `k`, every longer run from that spot does too. That first spot is done for good.

This means the left end never has to move back. Take in one spot on the right and add its fruit to a running total. While the run costs too much, drop its leftmost spot and take its fruit off. What is left is the longest run that fits and ends there. No amount is negative, so it also has the most fruit. This is called a sliding window.

A spot that is too far away on its own empties the run. An empty run has 0 fruit, and the next spot starts afresh.

The picture below runs this on the fourth example. Watch the lower grid: a red box crosses out the rest of its row, and a box that fits turns the ones below it grey.

<figure data-figure="window"></figure>

There are 21 runs, and only 9 were priced. The best one goes from 3 to 6 and holds 45 fruit.

### Why nothing is missed

The left end moves only when its run costs too much, and then no longer run from it can fit. So each right end gets the longest run that fits, and the answer is the best of those.

The common slip is to always go to the left end first. Take spots at 4 and 9 with 7 and 3 fruit, a start at 8 and 6 steps. Left first costs 4 + 5 = 9, so that run is thrown away and the answer comes out as 7. Right first costs 1 + 5 = 6. It fits, and the answer is 10.

### Cost

Each spot joins the run once and leaves it at most once, and pricing a run takes constant work. That is O(n) time. Only two ends and a few numbers are stored, so the space is O(1).
