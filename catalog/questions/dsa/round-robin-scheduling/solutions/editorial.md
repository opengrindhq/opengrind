## Simulate the slices

The rules for one slice are simple. The hard part is who runs next, above all when a process arrives just as another one's slice ends.

The plain way is to note when each process last began to wait. After every slice, look through all the processes for the one that has waited longest. That is correct, but slow. With 1,000 processes, bursts of 1,000 and a quantum of 1, there are a million slices. Each one would look at 1,000 processes, a billion looks in all.

**The order people join the wait is the order they leave it.** So nobody needs to be compared. Keep the waiting processes in a line, take the front one, and add to the back. That line is a queue, and operating systems call it the ready queue.

Each slice then has the same four parts:

1. Take the process at the front.
2. Run it for the quantum, or for the time it still needs if that is less. Move the clock forward by that much.
3. Let in every process that has arrived by now.
4. If the process still needs time, send it to the back. Otherwise, now is its finish time.

To let processes in without searching, sort them by arrival first, with the lower number first on a tie. One position in that order marks who arrives next, and it only moves forward.

The picture below runs this on the first example. Watch the first step: process 3 arrives at 2, exactly when the first slice ends, and it still gets in ahead of process 1.

<figure data-figure="slices"></figure>

### When nobody is waiting

The line can be empty while some processes are still to come. Then the clock jumps straight to the next arrival. Stepping there one unit at a time could take a million steps, and stopping would leave processes that never ran.

The picture below has such a gap. Watch the grey columns in the second step: the clock jumps over them.

<figure data-figure="idle-jump"></figure>

### Why the order is right

At the end of each slice, the line holds every process that has arrived and still needs time, in the order they began to wait. New arrivals keep this true, because they come from the sorted order. The process coming off the CPU began its new wait at this very moment. By the rules, it goes behind everyone who arrived by now, and part 4 puts it there.

Swap parts 3 and 4 and a tie comes out backwards. The picture below shows it with arrivals 0 and 2, bursts 4 and 2, and a quantum of 2.

<figure data-figure="wrong-tie"></figure>

### Cost

Sorting takes O(n log n). Each slice takes one process from the front and puts at most one back, so slices cost O(S), where S is the number of slices. Each process also arrives once. The total is O(n log n + S) time.

A process with burst `b` takes `b ÷ quantum` slices, rounded up. So S is at most a million here. The line, the sorted order and the time left are each one entry per process, so it is O(n) space.
