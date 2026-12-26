## Sort, then compare each step with the one before it

It's easy to see on a drawing where a line bends. The hard part is telling a tiny bend from none, using only numbers.

First, put the points in day order. Joining each point to the next one makes a step. A step has a rise, the change in price, and a run, the number of days it covers. Its steepness, also called its slope, is the rise for each day. The picture below does this for the first example.

<figure data-figure="by-day"></figure>

### The slow way

Start at the first point and make the line as long as you can. Before adding a step, check that it is as steep as every step already on the line. If it isn't, start a new line there.

That works, but it repeats itself. With 100,000 points on one line, it makes about 5 billion comparisons.

One comparison is enough. The steps already on the line are all equally steep, so matching the last of them means matching them all. So compare each step only with the one before it. That is about 100,000 comparisons.

### Comparing two steps

The simplest way is to divide each rise by its run and compare the decimals. The picture below tries that on three points that are far apart.

<figure data-figure="decimals"></figure>

So we need a comparison that doesn't divide. Two steps are easy to compare when they cover the same number of days: just compare their rises. And taking the same step several times stays on one line, so we can repeat a step as often as we like. Watch where both steps end.

<figure data-figure="same-days"></figure>

So multiply each rise by the other step's run, and compare the two heights. This is called cross-multiplying. Here it is on the steps that broke the decimals.

<figure data-figure="exact"></figure>

Now the whole method. The first step starts the count at 1. Every later step adds a line only if it bends away from the step before. The picture below walks the third example.

<figure data-figure="scan"></figure>

### Why it's correct

Days are distinct, so after sorting every run is above zero. Over the same days, equal heights mean equal steepness, and different heights mean a bend.

No straight line can go through a bend, so each bend needs a new line. Between two bends every step matches its neighbour, so one line covers them all. That makes the count of bends plus one the fewest possible.

An easy slip is to compare every step with the first one. It fails on `[[1, 1], [2, 2], [3, 4], [4, 6]]`.

<figure data-figure="first-only"></figure>

A single point has no step, so return 0 before counting. With two points there is one step and nothing to compare, so the answer is 1.

### Cost

Sorting `n` points takes O(n log n) time. The walk after it is O(n), so the sort decides the total. The walk keeps only a few numbers, so it needs O(1) space beyond the sorted list.

A rise or a run can be close to 10^9, so a height can be close to 10^18. That fits a 64-bit integer in C++ and Java, but not a 32-bit one. JavaScript's ordinary numbers are exact only up to about 9 × 10^15, so the heights there use BigInt.
