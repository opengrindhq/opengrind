## Try every value as the target

All the values must end at one number, the target, but nobody tells us which. A cheap value can travel far. An expensive one should hardly move.

Once we pick a target, the cost is plain arithmetic. Each position pays its price times its distance from the target.

Only numbers already in `nums` need trying. Between two neighbouring values, every step of the target changes the total by the same amount. So the total can't dip in the middle of a gap, and one end of the gap is always at least as cheap.

The picture below runs this on the fourth example. Watch the totals at the bottom.

<figure data-figure="every-value"></figure>

This is correct, but 100,000 different values make 10 billion payments to add up. That is O(n²) time. The set of targets and the list of payments take O(n) space.

The totals show a way out. They fall to one low point and then rise. If we could tell which way they are heading, we could stop without adding up a single total.

## Find the price-weighted middle

Stand at one target and move it up by one. Every value at or below it is now one step further away. Together they add the sum of their prices. Every value above it is one step nearer, and together they save the sum of theirs.

So compare the two sums. While the prices above are larger, moving up makes the total smaller.

The picture below climbs the values in rising order. Blue is what one step up adds, and orange is what it removes.

<figure data-figure="weigh"></figure>

We stop at the first value where blue is at least as large as orange. This is where the running sum of prices reaches half of all the prices. Its usual name is the **weighted median**: the middle of the list, if each value counted as many times as its price.

Now one more pass adds up the payments for that target.

<figure data-figure="pay"></figure>

### Why it's correct

Each value we passed had more price above it than at or below it, so a higher target was cheaper. After the stop, going higher only moves prices from the orange side to the blue side. So no later step up can lower the total again.

Two shortcuts fail:

- **The middle by count** ignores the prices. On values 1, 2, 10 with prices 1, 1, 100, it moves everything to 2 and pays 801. Leaving the 10 alone costs 17.
- **The most expensive position** ignores the others. On values 1, 2, 3, 100 with prices 5, 1, 1, 4, moving to 1 costs 399. Moving to 2 costs 398, because the three other positions together outweigh the price of 5.

Rounding is a quieter trap. With prices 2, 1, 2 the total is 5, and half of it is 2.5, not 2. Comparing the two sums avoids the division.

### Cost

Sorting takes O(n log n) time, and the two passes after it are linear. The sorted copy takes O(n) space. The total can reach 2,500,000,000,000,000 in the tests, so C++ and Java need 64-bit integers.
