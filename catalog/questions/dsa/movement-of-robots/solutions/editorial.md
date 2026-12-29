## Play out every meeting

One robot on its own is easy: it ends `d` away from its start. With many robots, every meeting sends two of them back, and each may meet others later.

The direct way is to play it out. Robots turn when they meet, so they never get past each other. Their left-to-right order never changes, and only neighbours that face each other can meet next. Two such neighbours close in at 2 units a second.

So find the pair that meets soonest, jump to that moment, and turn both around. Repeat until `d` seconds have passed. Then add the distance of every pair.

Two groups walking into each other can have about `n²/4` meetings, and each one touches every robot. That is O(n³) time and O(n) space, far too slow for 100,000 robots.

### What a meeting changes

The picture below runs this on the fourth example, a row for each second. Above, the robots turn when they meet. Below, walks from the same four starts never turn.

Watch the purple boxes. Above, two paths bend back there. Below, two walks cross and go straight on. Yet every row has the same boxes filled.

<figure data-figure="meetings"></figure>

Just after a meeting, one robot leaves that spot going left and one leaves it going right. We would see the same if they had walked through each other. Only which robot is which has changed, and a sum over every pair never asks that.

## Walk straight on, then add every pair

So drop the turns. A robot walking right ends at `nums[i] + d`, and one walking left at `nums[i] - d`. Call these positions the ends.

Now measure every pair of ends. In the picture below, each walk has a row and fills one square for each unit up to its end. The distance between two ends is the blue run of squares between them.

<figure data-figure="every-gap"></figure>

This is correct, but 100,000 robots make about 5 billion pairs. That is O(n²) time and O(n) space, still too slow. We need to count many distances at once.

## Sort the ends and keep a running total

Put the ends in order, smallest first. Then every earlier end is at most `p`, the end we are looking at. So its distance to `p` is `p` minus that end, with no absolute value.

Add that up over all `i` earlier ends. Together they give `p × i`, minus the sum of the earlier ends. That sum is easy to keep: each end joins it after its turn. The code calls it `prefix`.

The picture below shows it with squares. The `i` rows above `p` fit in a block `p` wide. Take away the squares already filled, and only the distances are left, in blue.

<figure data-figure="whole-block"></figure>

The grid of pairs fills a whole column at a time. Before, each of its boxes cost a step of its own.

### Why it's correct

A meeting never changes which places are taken, so the straight walks give the right ends. Each pair is counted once, when the later of its two ends takes its turn.

The sort can't be skipped, even when the starts are in order. With robots at 0, 1 and 6 walking `RLL` for 3 seconds, the ends are 3, -2 and 3. The second end is now the smallest, so its distance comes out as -5. The unsorted sum is 0, but the answer is 10.

### Big numbers

The sum can reach about 1.5 × 10^19, which is too large even for a signed 64-bit integer. So take the remainder by `10^9 + 7` each time you add to the sum, not once at the end.

Never take the remainder of the ends. A remainder of an end is a different place on the line, and the order would be wrong.

An end can reach 3 billion, which doesn't fit in 32 bits. Use 64-bit integers for the ends and both sums. A block and `prefix` stay within about 3 × 10^14, so they need no remainder.

### Cost

Sorting takes O(n log n) time, and the pass after it takes O(n). So the whole is O(n log n) time. The list of ends takes O(n) space.
