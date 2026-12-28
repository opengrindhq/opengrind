## Try every start for the last load

A full ship looks like the cheap choice, but it isn't always. Take ports 1, 1, 2, 2 with room for three boxes. Filling the ship takes 1, 1, 2 and leaves the last 2 behind: 3 + 2 = 5 trips. Two loads of two boxes make only 4.

So we have to choose where each load ends. First, what does one load cost? The ship goes out and comes back, which is 2 trips. Each time the port changes inside the load, that is 1 more. A load for ports 2, 2, 3 costs 3.

Now look at the last load. It ends with the last box, and it starts at some earlier box. The boxes before it are the same question on a shorter queue. If we already have that answer, we only add:

`total = fewest trips before the load + trips of the load`

Try every start whose load fits both limits, and keep the smallest total. Do this for the first box, then the first two, and so on. Building each answer from saved smaller ones is called dynamic programming.

The picture below runs this on the fourth example. Each step fills one row of the grid with the totals for one last box.

<figure data-figure="every-start"></figure>

It is correct, because every possible last load is tried. But with 100,000 boxes and loose limits, that is about 5 billion totals. The time is O(n²) and the space is O(n).

## Read only the cheapest start

Look at the same grid again, and compare each row with the one above it.

<figure data-figure="same-rise"></figure>

**A new last box adds the same amount to every start: 1 if the port changes, 0 if not.** So if one start is cheaper than another now, it stays cheaper. Only the limits can remove it.

That means we can compare starts without their totals. Let `changes[b]` count the port changes from box 0 up to box `b`. A load from `first` to `last` has `changes[last] - changes[first]` changes inside it. Its total splits into two parts:

- `fewest[first] - changes[first]` depends only on the start. Call it the start's price.
- `changes[last] + 2` is the same for every start.

So the best start is the lowest price among the starts that still fit. Two facts keep that easy to find:

- When a new box has a price no higher than an older start's, the older one is useless. It stops fitting sooner, and it is never cheaper. Drop it.
- The first box that fits only moves forward. A start that is over a limit never fits again.

The starts left have prices that rise from oldest to newest. We drop beaten ones at the back, and let starts that no longer fit go from the front. A list open at both ends is a deque, and one kept in order like this is a monotonic deque. The range of starts that fit is a sliding window.

The picture below finds the same trips with one read per box. Watch box 2: it waits behind box 0, then takes over when a load from box 0 no longer fits.

<figure data-figure="front-start"></figure>

### Why nothing is missed

A start leaves for one of two reasons. It is over a limit for good, or a newer start costs no more and fits for longer. Neither kind is ever needed again, so the front is always the best start.

The price must not charge for the port change into the load's first box. The ship comes from storage, and the 2 already covers that way out. Subtract `changes[first - 1]` instead of `changes[first]`, and ports 1, 2, 1, 3 with one box per load give 11 trips. The answer is 8.

### Cost

One step may drop several starts. But each box enters the deque once and leaves at most once. The first box that fits also only moves forward. That makes O(n) time in all, and O(n) space for the running counts, the prices and the deque.
