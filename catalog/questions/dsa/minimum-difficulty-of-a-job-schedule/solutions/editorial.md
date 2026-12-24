## Try every split

A day costs only its hardest job, so easy jobs are free next to a hard one. But moving the end of one day changes the next day too. You can't pick one good end without knowing the rest.

So try them all. Let the first day end after any job. Then ask the same question about the jobs that are left, with one day fewer. The cost is the first day's hardest job plus the best answer for the rest.

The picture below does this for the fourth example. Each box is a question: which job comes first, and how many days are left. Watch for the box that comes up twice.

<figure data-figure="every-split"></figure>

It is correct, because every schedule is one way down the tree. A box marked ∞ has jobs left with no day, or a day left with no job.

But 300 jobs over 10 days can be split in about 47 quadrillion ways. The time is O(n^d). The space is O(d), since the calls go at most `d` deep.

## Fill a table one day at a time

The two orange boxes had the same answer. What a set of jobs costs over some days doesn't depend on what happens on the other days. So work out each such cost once, and keep it.

Count from the front. Let a box hold the lowest cost of doing the first `i` jobs in some number of days. The newest day does the last few of them, starting at some job `p`. Jobs 0 to `p - 1` are then done with one day fewer, and that cost is already in a box.

So the cost of starting the newest day at `p` is a sum of two numbers: the box for the first `p` jobs, and the hardest job from `p` on. Try every `p` and keep the lowest sum.

The picture below fills the boxes for the fourth example. In the upper table, each column is one start for the newest day. The winning start has its jobs in orange. The purple box is the cost of the jobs before it.

<figure data-figure="one-day-more"></figure>

The answer is 13. The last day does job 3 alone, on top of 3 jobs in 2 days for 11. That 11 came from starting the second day at job 1. So the days are 3, then 8 and 6, then 2.

The code walks `p` back from the last job. That way the hardest job needs one comparison at each step, not a new scan. Saving the answers to smaller questions and building on them is called dynamic programming.

### Why nothing is missed

The newest day must start somewhere, and every start is tried. For each start, the jobs before it are done as cheaply as possible, because their box is final. So no cheaper schedule can exist.

### Traps

- **Changing one row in place.** The row for a new day must read the row for one day fewer. If you overwrite a single row from left to right, one day can be counted as two. On `pair`, jobs 5 and 6 over 2 days then return 6. The answer is 11.
- **Cutting at the biggest jumps.** In the first example, those are on both sides of the 8. Cutting there costs 4 + 8 + 2 = 14. Letting the 8 share a day with the 4 and the 1 costs 12.
- **Fewer jobs than days.** On `no-room`, the last box is still ∞. Return -1 before you start.

### Cost

There are `d × n` boxes, and each tries up to `n` starts. That is O(d × n²) time, about 450,000 starts at the limits. Only two rows of boxes are kept, so space is O(n).
