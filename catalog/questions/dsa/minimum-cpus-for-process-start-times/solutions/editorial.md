## Add one CPU at a time

It is tempting to count how many processes would overlap if none of them waited. But a process may wait, as long as it still ends in time. So how many CPUs can we do without?

Turn the question round. Pick a number of CPUs, and ask whether it is enough. Try 1, then 2, and stop at the first that works.

### Test one count

Sort the processes by ready time and serve them in that order. Nothing is lost by it. All processes run equally long, so trading two of them never makes the last one end sooner.

With `k` CPUs, the first `k` processes each get a CPU that has done no work. After that, which CPU is free first? Every process takes the same time, so CPUs free up in the order they were given work. The process at position `i` gets the CPU of the one `k` places before it.

So one line decides when a process begins: `begin = max(ready, finish[i - k])`. It ends `duration` later.

The picture below walks the fourth example, with one CPU and then with two. Watch the colours in the lower grid: each process takes over the CPU that is two rows up.

<figure data-figure="add-one"></figure>

With one CPU, D would end at 8, and the target is 7. The ends never go down along the sorted list, so everyone after D is too late as well. We can stop that test early. With two CPUs, C and D wait, but F still ends at 7.

### Cost

Sorting takes O(n log n) time. Each test looks at up to `n` processes, and there are as many tests as the answer, `k`. That is O(n log n + n × k) time and O(n) space. If 100,000 processes are all ready at once, the answer is 100,000, and this takes billions of steps.

## Binary search on the CPU count

One test tells us about many counts, not one. An extra CPU can always sit idle. So if 3 CPUs are enough, 4 are too. And if 1 is too few, anything less is as well.

So keep two counts, `lo` and `hi`, with the answer between them. `lo` starts at 1. `hi` starts at `n`, because with a CPU for each process nobody waits. Now test the middle count, `mid`:

- If it is enough, move `hi` onto `mid`. That count may be the answer, so keep it.
- If it is too few, move `lo` to `mid + 1`.

The test is the same as before. The last process in the sorted list is the last to end, so its end alone gives the verdict.

Watch the crosses in the picture below. They cover 4, 5 and 6 after a single test.

<figure data-figure="halve-counts"></figure>

When `lo` and `hi` meet, that count is enough and every smaller one is ruled out. Halving a range of possible answers like this is called binary search on the answer.

### Three traps

- **Counting overlaps.** On `example-4`, three processes would run at once if nobody waited. The answer is 2.
- **Skipping the sort.** On `unsorted-order`, the process ready at 5 is listed first. Served in that order, the other one waits for it, and the code says 2 instead of 1.
- **Moving `hi` below `mid`.** On `rising-eight`, 4 passes and is the answer. Moving `hi` to 3 throws it away, and the code returns 3.

### Cost

Sorting takes O(n log n) time. Halving `n` counts takes about log n tests, 17 for 100,000 processes, and each looks at every process once. So the total is O(n log n) time. The sorted copy and the finish times take O(n) space.
