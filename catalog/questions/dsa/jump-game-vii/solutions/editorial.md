## Read every start

From one position you may have many places to land, and some of them are dead ends. You can't tell which until later.

Always taking the nearest `0` fails. On `s = 0100110` with jumps of 2 to 3, it lands on position 2. Every position it can reach from there holds a `1`. Landing on position 3 instead gets to the end.

So turn the question round. For each position, ask: can any walk land here? Call the position reachable if one can.

The last jump to position `i` started somewhere from `i - max_jump` to `i - min_jump`. Call these positions its starts. Position `i` is reachable when it holds a `0` and at least one of its starts is reachable.

All its starts are earlier, so going from left to right, they are already decided. Saving each answer for later positions to use is called dynamic programming. The picture below decides the fourth example this way.

<figure data-figure="scan"></figure>

It is correct, because every start of every jump is considered. The trouble is a wide range with few reachable starts. Take 100,000 positions and jumps of 1 to 50,000. If positions 1 to 50,000 hold a `1`, every later `0` reads 50,000 starts and finds nothing. That is about 2.5 billion reads.

The time is O(n × (max_jump - min_jump + 1)). One saved answer per position takes O(n) space.

## Count the reachable starts

**When `i` moves on by one, its range of starts moves on by one too: at most one start joins and at most one leaves.** All the others were there a step ago, so reading them again tells us nothing new.

We also don't need to know which start is reachable, only that there is one. So keep a count of the reachable starts in the range:

- Position `i - min_jump` joins. If it is reachable, add one.
- Position `i - max_jump - 1` leaves. If it is reachable, take one off.

Then position `i` is reachable when it holds a `0` and the count is above zero. A range that moves along like this is called a sliding window.

The picture below runs it on the same string. Watch position 5: the only reachable start has just left, so the count drops to 0.

<figure data-figure="count"></figure>

### Why the count is never wrong

A position joins the range once and leaves it at most once. By the time it joins, it has been decided, because every jump is at least 1 long. So what we add when it joins is exactly what we take off when it leaves.

The count must be updated even when position `i` holds a `1`. The range still moves on, and a start skipped here would never be counted.

The range must stop at `i - min_jump`, not at `i - 1`. On `s = 0010` with both jumps 2, counting closer starts returns `true`. The only jump lands on a `1`, so the answer is `false`.

### Cost

Each position does two reads and one check, however wide the range is. That is O(n) time. The saved answers take O(n) space.
