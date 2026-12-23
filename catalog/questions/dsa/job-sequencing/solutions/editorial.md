## Latest free slot by scanning

Two jobs can want the same slot, and only one can have it. So there are two choices to make: which jobs to run, and where to put each one.

Trying every set of jobs is hopeless, since each extra job doubles the number of sets. Start with the job that pays the most instead. It seems wrong to turn it away, so give it a slot. But which one?

The earliest free slot looks tidy. The picture below tries it on the fourth example. Watch the job that pays 40, which is due by slot 2.

<figure data-figure="earliest"></figure>

The first two jobs could have waited, in slots 3 and 4. They took slots 1 and 2 instead, and the 40 was lost.

An early slot is useful to every job, but a late slot only helps jobs with late deadlines. So **give each job the latest free slot it can use**, and keep the early ones open.

The picture below runs the same jobs that way. Watch the count down from each deadline.

<figure data-figure="latest"></figure>

Now the 40 fits, and the total goes from 150 to 190. Making the best choice now, and never going back on it, is called a greedy algorithm.

### Why it is safe

Take any best schedule that agrees with all our choices so far. Now look at the next job, and at the latest free slot we picked for it.

- **The schedule leaves this job out.** Whatever it has in our slot pays no more, because we go in order of profit. Swap our job in, and nothing is lost.
- **The schedule runs this job in an earlier slot.** Swap the two slots. Our job is still in time, and the other job only moves earlier.

Either way, a best schedule agrees with us on one more job. If the job has no free slot, no schedule that agrees with us can run it, so dropping it is safe too.

Counting is not enough. A tempting shortcut takes a job whenever fewer jobs are taken than its deadline. On `count-check-trap`, the first job runs in slot 3 and the count becomes 1. The next job, due by slot 1, is then turned away, though slot 1 is free.

### Cost

Sorting takes O(N log N) time. Then each job may walk over every taken slot before its deadline. If all deadlines are late, 10,000 jobs make about 50 million steps. That is O(N²) time. The slots and the sorted copy take O(N) space.

## Latest free slot with union-find

The scan walks over the same taken slots again and again. Yet a taken slot never becomes free, so no later search needs to stop there.

So let each slot say where to look next. A free slot points to itself. When a job takes a slot, point that slot at the one before it. A search starts at the deadline and follows the pointers until a slot points to itself. Slot 0 is not a real slot: landing there means none is left.

Following pointers one slot at a time would be the scan again. So each search leaves shortcuts. When it stands on a taken slot, it makes that slot point where the next slot points, and jumps there. This is called path halving.

The picture below runs the fourth example. The row shows where each slot points, and the number marked at a taken slot is its job's profit. Watch the job that pays 30: it skips slot 3.

<figure data-figure="jumps"></figure>

Every job lands in the same slot as before, so the answer is the same. Slots joined by pointers form a group, and each group leads to one free slot, or to 0. Keeping groups this way is called union-find.

### Why no free slot is missed

A pointer only ever passes over taken slots. That holds when a slot is taken, because it points to its neighbour. It holds for a shortcut too, because a shortcut joins two such pointers. So the first free slot a search meets is the latest one in time.

### Cost

The searches take O(N log N) time together, because each one shortens the path for the next. The sort takes O(N log N) as well, so that is the total. The pointers and the sorted copy take O(N) space.
