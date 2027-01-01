## Check every pair

One task can pair with many others, and the lengths alone don't show which. 16 pairs with 8, and so does 40.

The simplest way is to add up every two tasks and see whether the sum is a multiple of 24. Starting the second task after the first keeps a task from meeting itself, and counts each pair once.

The picture below does this for `[16, 40, 8, 24, 48]`. The grid has one cell for every pair, and each step fills one. Watch the rows of 16 and 40. From the third column on, they turn green or grey together.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 500,000 tasks make about 125 billion pairs. That is O(n²) time and O(1) space, which is far too slow.

## Count tasks by the hours left over

Why do 16 and 40 behave alike? 40 hours is one whole day and 16 more. Adding a whole day never changes whether a sum is whole days. So only the hours left over matter: what remains after dividing the length by 24.

That leaves 24 kinds of task, 0 to 23. Each kind can be completed by only one kind:

- A task that leaves 8 needs one that leaves 16, because 8 + 16 fills a day.
- A task that leaves 0 is already whole days, so it needs another that leaves 0.

So take the tasks in order, and count how many earlier tasks left each number of hours. A new task reads one count, the one it needs. That number is how many pairs it makes with earlier tasks. Then the task joins its own count. This is called counting remainders, or counting modulo 24.

The picture below runs it on the same five tasks. The grid holds all 24 counts: add the row and column labels to get the hours left over. Watch the task of 8 hours. Two earlier tasks leave 16, so one look finds both pairs.

<figure data-figure="count-leftovers"></figure>

### Why nothing is missed

Take any valid pair. When we reach its later task, the earlier one is already in the count that task reads. So the pair is counted then, and only then. Every other task in that count also completes the day, so no wrong pair gets in.

### Three easy mistakes

The needed leftover is `24 - leftover`, except when the leftover is 0. Then it gives 24, and no task leaves 24. On `[24, 24, 24, 24]` a version with a spare count for 24 returns 0, but the answer is 6. Taking `% 24` once more turns the 24 into 0.

The order matters too. If a task joins its count before it looks, one that leaves 0 or 12 finds itself. On `[12, 5, 36]` that returns 3, but the answer is 1.

Last, the answer can be huge. If all 500,000 tasks are whole days, there are 124,999,750,000 pairs. That doesn't fit in 32 bits, so keep the total in a 64-bit integer.

### Cost

Each task costs one look and one update, so this is O(n) time. There are always 24 counts, however many tasks there are, so it is O(1) space.
