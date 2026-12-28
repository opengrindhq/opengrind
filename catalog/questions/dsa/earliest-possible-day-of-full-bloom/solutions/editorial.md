## Plant the longest growers first

Only one seed can be planted on a day, but any number can grow at once. So the planting order decides how long each seed waits, and some seeds can afford to wait more than others.

We could try every order and keep the best. For each one, keep a running total of planting days. A seed blooms on that total plus its own growing days, and the order is ready on its latest bloom day. But 10 seeds already have over 3 million orders, and there can be 100,000 seeds.

### Which seed should wait?

One tempting rule is to get the slow planting out of the way first. The picture below tries it on the fourth example. Watch how long seed 3 waits.

<figure data-figure="slow-planters-first"></figure>

All the planting takes 7 days in any order. Whichever seed goes last blooms on day 7 plus its own growth. Here that seed grows for 4 days, so the garden is ready on day 11. The seed at the end should be one that grows quickly.

The same is true of any two neighbours in the order. The next picture takes seeds 0 and 2, which stood side by side above, and swaps them.

<figure data-figure="swap-two"></figure>

The pair fills the same 5 days either way, so no other seed moves. What changes is which seed is planted last, on day 4. That should be the one with less growing left to do.

So sort the seeds by growing days, longest first, and plant them in that order. The picture below runs this on the same four seeds. Watch the blue parts get shorter as the rows start later.

<figure data-figure="long-growers-first"></figure>

The garden is ready on day 9. The answer comes from seed 0, not from the last seed, so we keep the largest bloom day as we go.

### Why it's correct

Take any order. If a seed stands right in front of one that grows longer, swap the two. The longer grower now blooms sooner. The other one takes over its last planting day but grows for less, so it blooms sooner than the longer grower did. The latest bloom never gets later. Keep swapping, and we reach the sorted order, so no order beats it. This is called an exchange argument.

Splitting the work on a seed doesn't help either. Line the seeds up by their last planting day, and plant each one in a single block in that order. By a seed's old last day, all the work on it and on the seeds before it was already done. So no seed finishes later than it did.

Seeds that grow equally long can go in either order: the later one of the two blooms on the same day.

One near miss is to add the longest growth to all the planting days. On `three-seeds` that gives 9 + 4 = 13, but the answer is 10. The longest grower is planted first, and its growth runs beside the other planting.

### Cost

Sorting takes O(n log n) time. The walk after it does constant work for each seed. The sorted list of seed numbers takes O(n) space.
