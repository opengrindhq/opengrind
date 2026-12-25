## Check every job for every worker

A harder job doesn't always pay more. So knowing the hardest job a worker can do doesn't tell us what they should take.

One thing makes the question simpler. A job is never used up, so no worker gets in another's way. Each worker can take their own best job, and we add up the pay.

The simplest way is to check every job for every worker. Skip the jobs that are too hard, and keep the best pay among the rest.

The picture below does this on the last example. Each row of the grid is one worker, and each step fills in one row.

<figure data-figure="every-pair"></figure>

It is correct, because no job is skipped without a reason. But every worker reads the whole list again. With `n` jobs and `m` workers that is O(n × m) time and O(1) space. For 10,000 of each, it is 100 million checks.

## Sort the jobs and keep the best profit so far

The jobs came in no useful order, so each worker had to look at all of them. Sort them by difficulty, keeping each job's pay with it.

Now a worker who can do one job can do every job to its left. So under each job we can write the best pay from the start up to there. Call that row `best`.

Watch what happens in the picture below when a harder job pays less. Its pay is crossed out, and `best` carries the earlier value on.

<figure data-figure="running-best"></figure>

### Reading a worker's answer

The jobs a worker can do are always one block at the left. The value of `best` under the block's last job is what that worker earns. If the block is empty, they earn 0.

In the picture below, look at the worker with ability 8. The last job they can do pays only 3, but `best` under it says 9.

<figure data-figure="open-block"></figure>

### Finding where the block ends

We don't need to walk along the block. Look at the job in the middle. If the worker can do it, they can do everything before it. If they can't, everything after it is too hard as well.

Either way, one look settles at least half of the jobs still unknown. This is binary search. The picture below runs it for all four workers.

<figure data-figure="search"></figure>

### Why it's correct

The block holds every job the worker can do, and no other. `best` at its end is the highest pay in the block. So each worker gets the most they could earn alone, and the workers don't compete.

Three slips are common:

- **Taking the pay of the last job in the block.** With difficulties `[1, 2]`, profits `[50, 10]` and one worker of ability 2, that gives 10. The answer is 50.
- **Leaving out equal difficulty.** A worker of ability 5 can do a job of difficulty 5. The search must move right when the two are equal.
- **Forgetting the empty block.** With no job to do, the position before the block's end is -1. In Python, `best[-1]` is the last value, so the worker would be paid for a job they can't do.

### Cost

Sorting takes O(n log n) time, and filling `best` takes one pass. Each worker needs one search of O(log n) steps. The total is O((n + m) log n) time. The sorted jobs and `best` take O(n) space.
