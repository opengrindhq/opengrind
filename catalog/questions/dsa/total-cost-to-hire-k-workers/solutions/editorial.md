## Keep the cheapest candidates at each end in heaps

We can't just take the `k` cheapest workers. A cheap worker in the middle of the line is out of reach until the ends come close enough. With `costs = [5, 9, 1, 9, 5]`, one hire and one candidate at each end, we pay 5, not 1. So we have to play the sessions out in order.

The direct way is to look at both ends afresh in every session. Read up to `2 * candidates` workers, hire the cheapest, and take them out of the line. This is correct. But with 100,000 workers and tens of thousands of hires, it reads billions of costs. Most of them are the same costs as the session before.

So what does one hire change? One group loses one worker, and the next worker waiting on that side takes the place. Nobody else moves. So keep the two groups from session to session, and repair only the one that changed.

### Playing one session

1. Compare the cheapest worker of each group. Hire the cheaper one.
2. If anyone is still waiting between the groups, the next one on that same side joins that group.

The picture below runs this on the third example. Watch session 3: the worker who asks 4 is cheaper than the one hired, but is still waiting.

<figure data-figure="sessions"></figure>

Each group has to answer one question fast: who is the cheapest? A min-heap does that. It keeps its smallest item in front, and adds or removes one in O(log n) time. Store each worker as a pair, cost and then position, so workers who ask the same come out in line order.

### Why it follows the rules

Everyone in the left group stands before everyone in the right group. So when the two fronts ask the same, the left one is the earlier worker.

The variables `lo` and `hi` mark the first and last worker still waiting. A worker who joins a group stops waiting, so nobody is ever in both. Once nobody waits, the two groups together hold everyone who is left. That is what the statement asks for when the ends overlap, so it needs no extra code.

One group may even run empty. Then we hire from the other.

### Two ways to get it wrong

**Never refilling.** This version builds the two groups once and only takes workers out. The picture below runs it on `costs = [4, 1, 2, 9, 9, 8, 3, 5]`, with 3 hires and 2 candidates.

<figure data-figure="no-refill"></figure>

**Not checking whether the groups meet.** On a short line, the first few and the last few can be the same people. The picture below takes 3 from each end of `costs = [5, 1, 1, 6]`, for 4 hires.

<figure data-figure="hired-twice"></figure>

Filling the left group first, and the right group only from those still waiting, avoids this.

### Cost

Each worker enters a heap at most once and leaves at most once, and each move takes O(log n). So the time is O(n log n). The heaps hold at most `n` workers, which is O(n) space.

The total can reach 100,000 × 100,000 = 10 billion. That is too big for a 32-bit integer, so use a 64-bit one.
