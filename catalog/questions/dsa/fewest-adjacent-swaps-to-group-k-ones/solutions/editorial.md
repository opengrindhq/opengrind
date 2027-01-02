## Price each group directly

It is hard to count the swaps by watching the ones travel, because where each one stops depends on the others.

There is a calmer way to look at it. For each one, count the zeros before it. Swapping a one with a neighbouring zero changes its count by 1, and no other one's count. When `k` ones stand side by side, no zero lies between them, so their counts are equal.

The picture below gathers five ones of the fourth example. Watch the counts under the cells.

<figure data-figure="two-swaps"></figure>

So the question becomes: how many steps of 1 make `k` counts equal?

First, which ones should we gather? Ones never need to pass each other, so the chosen ones stay in order. Take `k` neighbours among the ones. Skipping a one inside the group never helps, because swapping a far one for it only shortens the trip.

Next, which count should they meet at? Use the middle one's, and call it the level. With five ones, a level 1 higher takes at least three counts further away and brings at most two closer. The same holds for 1 lower. So no level beats the middle count, the median. The middle one stays still and the others close in on it, so the plan always works.

A one at position `p` with `j` ones before it has `p - j` zeros before it. The picture below tries every group of five. A column is a one's count, and the shading reaches up to the level.

<figure data-figure="every-group"></figure>

The groups cost 4, 2 and 3 swaps, so the answer is 2.

This is correct but slow. Each group adds up `k` gaps, which is O(n × k) time. With 90,000 ones and a `k` in the thousands, that is hundreds of millions of steps. The list of counts takes O(n) space.

## Gather around the median, with prefix sums

Two neighbouring groups share all but one of their ones, yet we add up every gap again.

The counts never go down from left to right. So in any group, the ones before the middle are all at or below the level, and the ones after it are all at or above. That means we don't need the single gaps. For each side, the number of ones and the sum of their counts are enough:

- Before the middle: `level × left_count - left_sum` swaps.
- After the middle: `right_sum - level × right_count` swaps.

To get a sum quickly, keep running totals, called prefix sums. `pref[j]` is the sum of the first `j` counts. The sum of any stretch is then one entry minus an earlier one.

The picture below prices the same three groups. The blue totals give the blue columns' sum, and the orange totals give the orange columns' sum.

<figure data-figure="two-totals"></figure>

The costs are 4, 2 and 3 again, each from four totals. Moving a group of fixed size along a list one place at a time is called a sliding window.

### Where near misses go wrong

Using raw positions instead of zero counts is the common mistake. On `nums = [1, 0, 1]` with `k = 2`, the positions are 2 apart, but one swap is enough. A one stops beside its neighbour, not on top of it.

When `k` is even, the two sides differ in size: `k / 2` ones before the middle and one fewer after it. Count each side separately. Either of the two middle ones gives the same cost.

### Cost

Counting zeros, building the totals and pricing the groups each take one pass, so this is O(n) time. The counts and totals take O(n) space. The totals can reach 2.5 billion, so keep them in 64 bits.
