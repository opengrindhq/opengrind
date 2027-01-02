## Try every pair of rides

We have to choose three things: a land ride, a water ride, and which one goes first. A ride that opens early may take long. A quick ride may open late.

The simplest way is to try everything. Say land ride `i` goes first. It begins when it opens and ends at `land_start[i] + land_duration[i]`. The water ride begins at that time, or at its own opening time if that is later. Add its duration to get the finish.

Do the same with the water ride first, and keep the smaller finish over all pairs.

The picture below runs this on the fourth example. Watch the blank cells between two rides: that is the visitor waiting for a ride to open.

<figure data-figure="every-pair"></figure>

This is correct, because no pair and no order is skipped. But 100,000 rides of each kind make 10 billion pairs. That is O(n × m) time and O(1) space, which is too slow.

## Earliest finish of each kind

Fix the order for now: land first. What does the water ride need to know about the land ride? Only when it ends. Its opening time and its length no longer matter.

So a land ride that ends sooner is never worse. Any water ride that could begin after the later one can begin just as early, or earlier, after the sooner one. That leaves one land ride worth taking first: the one that ends soonest.

The picture below finds it. Ride 0 opens first, but it is long. Ride 1 ends sooner, so it wins.

<figure data-figure="soonest-land"></figure>

Now one pass over the water rides is enough. Each begins at 4, when the land ride ends, or at its own opening time if that is later. Watch water ride 2: it opens at 5, so the visitor waits.

<figure data-figure="land-first"></figure>

Water ride 1 wins here with a finish of 5. On its own, water ride 0 would end sooner, at 3. But nobody can begin it before 4 now, and it is the longer of the two. So we try every ride for the second place, and don't reuse the soonest end.

The other order works the same way. The water ride that ends soonest is ride 0, at 3.

<figure data-figure="water-first"></figure>

The answer is the smaller of the two results. Taking the best choice for the first ride, and never going back on it, is called a greedy method.

### Why nothing is missed

Take any best plan, and say its first ride is a land ride. Swap that ride for the land ride that ends soonest. The second ride can keep its time, so the plan finishes no later. Our pass over the second rides checks that swapped plan. The same holds with water first.

### Where it goes wrong

- **Forgetting the opening time of the second ride.** On `idle-wait-trap`, the land ride is over at 1 but the water ride opens at 10. The answer is 11, not 2.
- **Picking the first ride by when it opens.** On `best-inside`, that gives 10 instead of 7.
- **Trying only one order.** In the second example, land first finishes at 17. Water first finishes at 15.

### Cost

Each list is read twice, with constant work for each ride. That is O(n + m) time. We keep four numbers, whatever the size of the lists, so the space is O(1).
