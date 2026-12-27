## Sort, then accumulate bursts

A process waits for everything that runs before it, but the input doesn't list the processes in the order they run. So there are two jobs: find the running order, then find how long each process waits.

### First, the order

The highest priority runs first, and equal priorities run in position order. Sorting by those two rules gives the whole running order at once.

We sort the positions, not the priorities themselves. A priority on its own no longer says which process it came from. A position does, and it still leads back to the burst and the priority. The picture below does this for the fourth example. Watch the green pair. They tie, so they keep their input order.

<figure data-figure="running-order"></figure>

### Then, the waits

The direct way is to take each process and add up the bursts of all those ahead of it. That is correct, but it repeats itself. The tenth process adds nine bursts, and the eleventh adds the same nine again, plus one. For 10,000 processes that is about 50 million additions.

**The insight:** the next process waits for the same bursts as the one before it, plus one more. So a single clock, moved forward by each burst, always reads the next wait.

Walk the running order with the clock at 0. For each process `i`:

1. Its waiting time is what the clock reads now.
2. Add its burst to the clock.
3. Its turnaround time is what the clock reads now.

The picture below runs this on the same example. Its rows are in running order. Watch where the orange cells of each row end: exactly where the blue cells of the row above end.

<figure data-figure="timetable"></figure>

Each step fills position `i` of both answers, not the next free place. That is how the answers end up in input order while the walk follows the running order. A total kept this way, over everything so far, is called a prefix sum.

### Why it's correct

All the processes are there at time 0, so the running order never changes once it is sorted. There are no gaps either: one process starts the moment the last one ends. So the clock is always the sum of the bursts that ran before, which is the wait by definition.

### Where it goes wrong

The common slip is to sort from low to high and then reverse the list. That puts the priorities in the right order, but it reverses the ties too. The picture below runs that version on two processes with equal priority.

<figure data-figure="flipped-tie"></figure>

Put both rules in the comparison instead: higher priority first, then lower position. In Python the key `(-priority[i], i)` does it.

### Cost

Sorting `n` positions takes O(n log n) time. The walk visits each process once, so it is O(n), and the sort decides the total: O(n log n). The order and the two answers hold `n` numbers each, so the space is O(n). The clock ends at 10⁸ at most, which fits in a 32-bit integer.
