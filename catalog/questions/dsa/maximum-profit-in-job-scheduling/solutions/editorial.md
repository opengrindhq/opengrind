## Compare every pair of jobs

One long job can block two short ones. Is it worth it? That depends on what each earns, so no simple rule decides.

Taking the best paid job first looks reasonable. The picture below runs that rule on three jobs.

<figure data-figure="best-paid"></figure>

Taking the job that ends first fails too, because it ignores profit. With a job from 1 to 3 earning 1 and a job from 2 to 4 earning 50, it earns 1.

So let's compare totals instead. The jobs we take run one after another, so one of them is last. For each job, find the most we can earn if it is the last one taken. Only jobs that end by its start can come before it. Take the best total among those, or 0 if there are none, and add this job's profit.

Go in order of when the jobs end, so that those earlier totals are ready. The picture below runs this on the fourth example. Watch the green jobs: they end by the start of the blue one, so only they can come before it.

<figure data-figure="chain"></figure>

This is correct, because it tries every possible job before each one. But 50,000 jobs make over a billion pairs to check. That is O(n²) time, with O(n) space for the totals.

## Sort by end, then search for the last compatible job

For each job, we checked every earlier one to find those that end by its start. The picture below shows where those jobs are, first in the order given, then in order of end.

<figure data-figure="block"></figure>

In order of end, they are always the first few jobs. So we don't need each of them. We need one number: the best total from those first few.

Let `best[i]` be the most we can earn from the first `i` jobs. For each job there are two choices:

- **Take it.** Let `k` be how many jobs end by its start. The total is `best[k]` plus this job's profit.
- **Skip it.** The total is `best[i - 1]`, the best without this job.

Keep the larger one. Watch the two arrows in the picture below: each box is filled from boxes that are already final.

<figure data-figure="take-or-skip"></figure>

Building each answer from smaller answers we kept is called dynamic programming. To find `k`, use binary search: the end times are sorted, so each look halves the places left. For 50,000 jobs that is about 16 looks, not up to 49,999.

### Why it is correct

The best set from the first `i` jobs either has job `i` or it doesn't. If it doesn't, `best[i - 1]` covers it. If it does, the other jobs must all end by its start. Any other earlier job ends after job `i` starts, and no later than job `i` ends, so the two clash. The jobs left are exactly the first `k`, and `best[k]` is the most they can earn.

### The trap: jobs that touch

A job may start at the moment another ends, so `k` must count ends equal to the start. Take three jobs, 1 to 3, 3 to 5 and 5 to 7, earning 1, 2 and 3. All three fit, for 6. Counting only the ends strictly before each start gives 4.

### Cost

Sorting takes O(n log n) time. Each of the `n` jobs then needs one O(log n) search, so the total is O(n log n). The sorted jobs and the boxes take O(n) space.
