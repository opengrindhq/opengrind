## Try every set of removals

Taking a balloon off fixes one clash, but it can bring two others together. So it isn't clear which ones should go.

The simplest way is to try every set of balloons. For each set, add up its times and look at what is left. If no two neighbours share a colour, the set counts. Keep the least cost among the sets that count.

The picture below tries all eight sets on three balloons of one colour, with times 1, 5 and 1. Watch which rows turn green: only the ones that leave at most one balloon.

<figure data-figure="every-set"></figure>

This is correct, because no set is skipped. But each extra balloon doubles the number of sets. With `n` balloons there are `2^n`, and checking one takes O(n). That is O(2^n n) time and O(n) space, so only short ropes finish.

## Keep the costliest balloon in each run

On those three balloons, only one could stay. The cheapest answer kept the one with the largest time.

The same holds anywhere on the rope. Call a stretch of one colour, side by side, a run. If two balloons of a run stayed, everything between them has that colour too. So somewhere in the run, two alike would be neighbours. Only one balloon of each run can stay, and all the others must be paid for. Keeping the one with the largest time makes that bill smallest.

The picture below cuts the third example into its four runs. Watch the bill: each run pays its times added up, minus its largest time.

<figure data-figure="runs"></figure>

### Why the runs don't affect each other

No run can pay less than its sum minus its largest time, whatever happens elsewhere. So the total can't be lower than all those costs added up.

That total is also enough. One balloon of every run stays, and runs next to each other have different colours. In the example, colour `k` comes back after `m`. The `m` stays, so the two `k` balloons never touch.

### One pass over the rope

We don't need to store the runs. While reading a run, we remember the sum of its times and its costliest balloon so far. When the colour changes, or the rope ends, we pay the sum minus the largest time. Then we start again.

The picture below reads the same rope one balloon at a time. Watch balloon 1: it costs more than balloon 0, so it takes over as the one to keep.

<figure data-figure="one-pass"></figure>

Picking the cheapest step in each run, without looking at the rest of the rope, is called a greedy choice. It is safe here because the runs don't affect each other.

Two near misses fail. Always removing the later of two matching balloons pays 5 on times `[1, 5]`, where the answer is 1. Removing only the cheapest balloon of each run pays 1 on `[1, 5, 1]`, but the two balloons left still match. The answer there is 2.

### Cost

Each balloon is read once, so the time is O(n). We store a few numbers and positions, however long the rope is, so the space is O(1).
