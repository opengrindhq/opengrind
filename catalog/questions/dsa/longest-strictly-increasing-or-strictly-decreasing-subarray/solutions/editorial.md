## Check every subarray

A steady stretch can start anywhere and end anywhere, and it can go up or down. Nothing in the list says where the longest one is.

So try them all. For each start and each end, compare the neighbours inside the stretch. If they all rise, or all fall, it is steady. Keep the longest steady one.

The picture below does this on the first example, one stretch at a time. Watch the rows: once a stretch breaks, every longer one from the same start is broken too.

<figure data-figure="every-stretch"></figure>

It is correct, because no stretch is skipped. A list of n values has about n²/2 stretches, and checking one takes up to n steps, so the time is O(n³). The check needs only a few variables, so the space is O(1). The Python code also copies each stretch, which takes O(n) while it is checked.

With at most 50 values that is about 20,000 pairs of neighbours, so this is fast enough here. But it compares the same neighbours again and again.

## Grow or restart in one pass

Look at a stretch from its end. The longest climb ending at a value depends only on the value before it and the climb that ended there. If this value is larger, it joins that climb. If not, the climb is this value alone. A drop works the same way in reverse.

So at each value, keep two lengths:

- `climb`: the longest steady climb that ends here.
- `drop`: the longest steady drop that ends here.

Both start at 1, for the first value alone. Then each new value has three cases:

- **Larger than the one before:** `climb` grows by 1, and `drop` restarts at 1.
- **Smaller:** `drop` grows by 1, and `climb` restarts at 1.
- **Equal:** both restart at 1.

The picture below walks the third example, which meets all three cases. Watch the blue cell: it grows from the orange one just before it.

<figure data-figure="grow-or-restart"></figure>

The longest steady stretch is 9, 1, 0, a drop, so the answer is 3.

### Why nothing is missed

Every steady stretch ends at some value. At each value we hold the longest climb and the longest drop that end there. So the longest one of all is counted at the value where it ends.

Restarting is safe too. When the list turns, or two neighbours are equal, no steady stretch can reach across that point. The crossed-out values can't help any later stretch.

### The traps

**Equal values are not a climb.** The picture below runs code that lets them through, on `[5, 5, 5, 6]`. It returns 4, but the answer is 2.

<figure data-figure="equal-let-through"></figure>

**Drops count as well.** On `[9, 7, 4, 2]` the whole list is a drop, so the answer is 4. Code that keeps only `climb` returns 1.

**The other length must restart.** On `[1, 50, 1, 50, 1, 50]` the list turns at every step, so the answer is 2. If a fall leaves `climb` as it was, each rise adds to an old climb, and the code returns 4.

A list with one value never enters the loop, so `best` must start at 1.

### The cost

Each value is compared once, with the one before it, so the time is O(n). For 50 values that is 49 comparisons. The pass keeps three numbers, so the space is O(1).
