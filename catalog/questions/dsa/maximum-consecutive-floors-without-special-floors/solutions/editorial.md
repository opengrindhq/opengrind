## Walk every floor

A plain run can start anywhere and stop anywhere, and the list doesn't say where. The list isn't even in floor order.

The simplest way is to walk the building. Put the special floors in a set, so asking "is this floor special?" is quick. Then go up one floor at a time and count plain floors in a row. A special floor sends the count back to 0. Keep the largest count seen.

The picture below walks the first example. Watch the count under each floor: it climbs along a run and drops to 0 at a blue floor.

<figure data-figure="every-floor"></figure>

It is correct, because every run is counted floor by floor. But the time depends on how tall the building is: O(top - bottom). That can be a billion steps, even with a single special floor. The set of `n` special floors takes O(n) space.

Most of those steps only add 1. We want to get a whole run's length at once.

## Sort the special floors and measure the gaps

Look at what stops a run of plain floors. It is either a special floor or an end of the building.

The ends are easy to forget, so we remove the difference. Pretend that the floor just below `bottom` and the floor just above `top` are special too. An extra value like this, added so the edges need no case of their own, is called a sentinel.

The picture below shows the three runs of the first example, then the two pretend floors.

<figure data-figure="bounds"></figure>

Now each run lies between two special floors with no other special floor between them. Sorting the list puts those two side by side. If they are `prev` and `cur`, the plain floors between them number `cur - prev - 1`. The 1 comes off because `cur` itself is special.

So sort, step through the neighbours, and keep the largest gap. The picture below does this on the same building. Watch the pointers jump over whole runs.

<figure data-figure="measure"></figure>

The gaps hold 1, 0, 3 and 3 plain floors, so the answer is 3. The walk needed ten steps, one for each floor. Here four subtractions are enough.

### Why nothing is missed

Every plain floor lies in exactly one gap between sorted neighbours, and every floor inside a gap is plain. So each gap is one whole run, and no run is left out.

Both parts of the setup matter:

- **The order.** Measuring in the order given breaks this. On `bottom = 3`, `top = 25`, `special = [24, 14, 9]`, it starts with a gap of 21 that has floors 9 and 14 inside it. The answer is 9.
- **The two ends.** Measuring only between real special floors loses the end runs. In the second example the one special floor is 2, so there is no pair to measure and the result is 0. The answer is 4.

### Cost

Sorting `n` special floors takes O(n log n) time, and measuring the gaps takes O(n). The height of the building no longer matters. The sorted copy of the list takes O(n) space.
