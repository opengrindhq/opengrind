## Keep the cheapest total for every step

Every move is a choice between two steps, and a cheap choice now can cost more later. A tempting rule is to always move to the cheaper of the next two steps. The picture below tries it on fees 1, 2, 3, 4.

<figure data-figure="cheaper-step"></figure>

The rule pays 6, but 4 was enough. So one fee at a time can't decide the route.

Trying every route would be correct. But each step offers two moves, so the number of routes explodes. At 1,000 steps there are more than 10^200 of them.

Look at how you arrive instead. You reach step `i` by a move from step `i - 1` or from step `i - 2`. There is no other way in. So if we know the least total to stand on each of those two, we can work out step `i` with two sums and one comparison.

Let `best[i]` be the least total paid to stand on step `i`, before paying its own fee:

- From one step below: `best[i - 1] + cost[i - 1]`.
- From two steps below: `best[i - 2] + cost[i - 2]`.

`best[i]` is the smaller sum. Steps 0 and 1 are free starts, so both begin at 0.

The picture below fills the totals for the last example. Blue is one step below, and orange is two below. Watch which column the arrow comes from.

<figure data-figure="every-total"></figure>

Follow the arrows back from the top: step 4, step 2, step 0. Their fees are 5 + 2 + 4 = 11.

### Why it's correct

Take the cheapest route to step `i` and remove its last move. What is left must be the cheapest way to stand on the step it came from. If it weren't, we could swap in the cheaper way and pay less. We compare both possible last moves, so nothing is missed.

Building an answer from smaller answers already worked out is called dynamic programming.

Two slips are common. Starting `best[1]` at `cost[0]` forgets the free start on step 1, and on `[7, 2, 9]` it returns 9, not 2. Stopping at the last step forgets that its fee may still have to be paid. The answer is `best[n]`, one place past it.

### Cost

Each step takes two sums and one comparison, so this is O(n) time. The list holds `n + 1` totals, so it takes O(n) space.

## Keep only the last two totals

Each sum reads only the two totals just below it. Older totals are never read again, so we can let them go. Keep `below_one` for one step below, and `below_two` for two steps below.

The picture below climbs the same stairs. The colours mean the same. Watch the two names move up, and the crossed-out totals behind them.

<figure data-figure="two-totals"></figure>

The totals are the same as before, and so is the reason they are right. Only the storage changed.

The order of the updates matters. Move `below_one` into `below_two` first, and only then store the new total in `below_one`. The other way round, the older value is lost and both names hold the new total.

### Cost

It is still one pass, so O(n) time. Two totals are kept however tall the staircase is, so it takes O(1) space.
