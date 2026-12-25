## Track every reachable intersection, road by road

Walks may double back, so there is no end to them. Waiting at red lights makes their times hard to compare, and we want the second smallest, not the smallest.

One fact makes this simpler: all the lights change together. Two walks that cross the same number of roads leave and arrive at the same minutes, whichever roads they took. And one more road always means a later arrival. So the second smallest time belongs to the second smallest number of roads.

The simplest way to find that number is to follow every walk at once. Keep the set of places you could be after exactly `k` roads. Take every road out of that set, and you have the set for `k + 1`. Each time the last intersection is in the set, note `k`. The second one noted is the count we want.

The picture below does this on the fourth example. Watch the last column.

<figure data-figure="every-place"></figure>

This is correct, because each row holds every place a walk of that length can end. But each step may go through all the intersections and roads again. In a row of 10,000 intersections, the second count is 10,001. With `L` for the second count, that is O(L (n + m)) time and O(n + m) space, for `n` intersections and `m` roads. It is too slow, because it keeps coming back to places it has already seen.

## Two fewest-road counts, then simulate the lights

A place doesn't need every count that reaches it. The two smallest different ones are enough.

Say a walk reaches some place at its third smallest count. Swap that first part for the smallest one, or for the second smallest. Both new walks end sooner, with two different counts. So the longer walk can't be the second smallest at the end.

So give each place two counts: the fewest roads, and the next larger number. Fill them with a queue, a line where arrivals leave in the order they joined. Take an arrival out, try each road from it, and put every new count at the end. Counts leave the queue in rising order, so the first to reach a place is its fewest. The next larger one is its second. This is breadth-first search, with two visits to each place instead of one.

The picture below runs it on the same roads. Watch intersection 4: two arrivals tie at 2 roads, and only the first is kept.

<figure data-figure="two-counts"></figure>

Now turn the count into minutes. The minute divided by `change`, rounded down, numbers the light's phases from 0. An even phase is green, so you leave at once. An odd phase is red, so you wait for the next phase to start. The picture below walks the 3 roads from the search.

<figure data-figure="lights"></figure>

### The two traps

A tie is not a second count. On `diamond-tie`, two walks of 2 roads reach the end. Keeping both gives 4 minutes, but the answer is 10.

The second count isn't always two more than the fewest. Going back and forth over a road does add two. But a loop with an odd number of roads can add just one. On `odd-cycle`, the fewest is 3 roads and the second is 4. Adding two there gives 39 minutes, and the answer is 31.

### Cost

Each place joins the queue at most twice, and each time we look at its roads once. That is O(n + m). The second count is at most two more than the fewest, so walking it takes O(n) steps. The total is O(n + m) time. The lists of roads, the counts and the queue take O(n + m) space.
