## Run one interval at a time

Equal letters must be kept apart, and other letters can fill the time between them. The hard part is knowing how much of that time stays empty.

The direct way is to run the machine. In each interval, look at the letters that are not waiting. Run the one with the most jobs left, since it still needs the most waits. If every letter with jobs left is waiting, the interval is idle.

The picture below does this for `A, A, A, B, B, B, C` with `n = 2`. Each step fills one column. Watch interval 6: A and B are both waiting and C is finished, so nothing can run.

<figure data-figure="one-slot"></figure>

This is a greedy choice, and it gives the right count. But it walks through every interval, idle ones too, and looks at up to 26 letters in each. That is O(26 × T) time, where T is the answer. With 10,000 equal letters and `n = 100`, T is about a million. The space is O(1), because there are only 26 letters.

## Count the rows of the most frequent letter

We only need the length, not the schedule. The letter with the most jobs decides it, because its waits have to pass whatever else we run.

Say that letter has `most` jobs. Each one but the last starts a full row: the job, then `n` intervals of waiting. So there are `most - 1` full rows of `n + 1` intervals, then a short last row.

The picture below lays out the same jobs in rows. Watch where each letter goes. B ties with A, so it needs a place in the last row too. C has fewer jobs, so it only uses up a wait.

<figure data-figure="rows"></figure>

The length is `(most - 1) × (n + 1) + tied`, where `tied` is how many letters have `most` jobs. Here that is 2 × 3 + 2 = 8.

### When there are too many jobs

Sometimes the other letters don't all fit in the waits. The picture below runs the fourth example. The rows have room for 7 intervals, but there are 8 jobs. Watch T: it goes on the end of a full row.

<figure data-figure="full"></figure>

A longer row only moves equal letters further apart, so it is always allowed. Every wait is now in use, so nothing is idle, and the answer is the number of jobs. That is why we take the larger of the two numbers.

### Why it's correct

**No schedule is shorter.** Each tied letter needs `(most - 1) × (n + 1) + 1` intervals from its first job to its last. No two tied letters can finish in the same interval, so each one after the first adds at least one more. And every job needs an interval of its own.

**This length is always enough.** Place the tied letters first, one column each. Then place the others, busiest first, down one column of the full rows and then the next. A letter with fewer than `most` jobs never lands twice in one row, and its jobs stay far enough apart.

Two near misses:

- Adding 1 for the last row, not `tied`. On `A, A, A, B, B, B, C` with `n = 2` that gives 7, but the answer is 8.
- Making a row `n` long, which forgets the job itself. On `A, A, B` with `n = 2` that gives 3, but the answer is 4.

### Cost

Counting the jobs is one pass, and the rest looks at 26 counts at most. That is O(m) time for `m` jobs, however large `n` is. The counts take O(1) space.
