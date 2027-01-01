## Walk every step

The checkpoints only say where each leg stops. The sectors passed on the way count too, and the list doesn't name them.

So replay the race. Keep a count for each sector. Count the starting sector once. Then move forward one sector at a time until the runner reaches the next checkpoint, adding one visit for each sector it moves onto. After sector `n`, go to sector 1.

At the end, find the highest count and return every sector that has it.

The picture below walks the second example: 6 sectors, checkpoints 2, 5 and 3. A sector's first visit goes on the first row, and its second visit goes on the second row. Watch where the second row begins.

<figure data-figure="walk"></figure>

Each visit is counted when the runner moves onto a sector. So a checkpoint shared by two legs is counted once.

With `m` legs of fewer than `n` steps each, this takes O(n × m) time. The counts take O(n) space. That is fast enough here, since 100 legs on 100 sectors make fewer than 10,000 steps. But the rows show that most of this work can't change the answer.

## Compare the first and last checkpoint

Look at the rows again. The runner never skips a sector, so `n` visits in a row cover the whole track once. That fills one row. The next visit is on the starting sector again, so every row begins there.

A full row gives each sector one visit, so it favours none of them. Only the last row can make a difference. It begins at the first checkpoint and stops at the last one. Its sectors have one visit more than the rest, so they are the answer.

The checkpoints in the middle only decide how many full rows there are. We never need to read them.

Call the first checkpoint `start` and the last one `end`. If `start` is at most `end`, the last row goes straight from one to the other. So go through the sectors from 1 to `n`, and keep each one from `start` to `end`. The picture below uses the same example.

<figure data-figure="no-wrap"></figure>

If `start` is above `end`, the last row passes sector `n` and continues from sector 1. The answer is then two parts: 1 to `end`, and `start` to `n`. Keep a sector when it is at most `end` or at least `start`. The next picture shows a race that starts at 5 and ends at 2. Checking sectors in order gives the answer in ascending order, with no sorting.

<figure data-figure="wrap"></figure>

### When every sector ties

The last row may be full too. Then the race ends just before the sector where it began, and every sector ties. The same rule covers it. With `n = 7`, `start = 5` and `end = 4`, the parts 1 to 4 and 5 to 7 make the whole track.

### The mistake to avoid

It is tempting to take every sector from the smaller checkpoint up to the larger one. That works only when `start` is at most `end`. With `n = 4` and `rounds = [3, 1]`, the runner goes 3, 4, 1. The answer is 1, 3 and 4, but this mistake returns 1, 2 and 3.

### Cost

We read two checkpoints and check each of the `n` sectors once, so this is O(n) time. The answer takes O(n) space, and nothing else grows with the input.
