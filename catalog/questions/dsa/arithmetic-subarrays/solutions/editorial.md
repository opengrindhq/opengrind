## Sort each query's values

A query's values may be rearranged, so the order you see them in proves nothing. Some other order might work.

The direct way is to try every order and check its gaps. Ten values already have more than three million orders, and a query here can hold 500. That can never finish.

But only one order is worth checking. Suppose the values do form a progression. The same gap repeats all the way, so the list only climbs, only falls, or stays level.

A list that climbs all the way is the values from smallest to largest. One that falls is the same list read backwards, and its gaps are equal too. So sort the values, and look at that order alone.

For each query, copy its values and sort the copy. The first gap is the one to match. If every later gap equals it, the answer is true. One gap that differs makes it false.

The picture below runs both queries of the first example. Watch whether the blue values stand evenly.

<figure data-figure="gaps-in-order"></figure>

### Why it's correct

If every gap matches in sorted order, that order is itself a progression, so true is right.

If one gap differs, sorted order is not a progression, and neither is its reverse. Those were the only two orders that could be. So false is right as well.

Two values have a single gap, so they always pass. Equal values have a gap of 0 everywhere, so they pass too.

### The traps

**Checking the order given.** On the same example, this version says false to a query whose values fit perfectly.

<figure data-figure="order-given"></figure>

**Checking only that values land on spots.** You could skip the sort. The smallest value, the largest and the count fix where the values of a progression must stand. It is tempting to ask only whether each value lands on one of those even spots. The picture below runs that on `[2, 6, 0, 2]`.

<figure data-figure="spots-hit"></figure>

The missing check is that no spot is hit twice. With as many values as spots, no repeat means no empty spot.

**Sorting the array itself.** Queries can overlap, so the next one would read values that have moved. Take `[9, 1, 5, 3, 7]` with queries 0 to 2 and 2 to 4. Sorting the first three in place puts 9 at position 2. The second query then sees 9, 3, 7 instead of 5, 3, 7, and wrongly says false.

### Cost

Call the number of queries `m` and the length of `nums` `n`. A query holds at most `n` values. Sorting them takes O(n log n) time, and measuring the gaps takes O(n). So all the queries take O(m × n log n) time.

With 500 of each, that is a few million steps. The copy takes O(n) space.
