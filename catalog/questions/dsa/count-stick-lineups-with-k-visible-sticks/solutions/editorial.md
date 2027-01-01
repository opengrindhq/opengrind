## Check every lineup

One lineup is easy to check. The hard part is that there are so many of them, and we have to count the right ones without looking at each.

Start by looking at each anyway. Make every order of the sticks. Walk each one from the left and remember the longest stick so far. A stick longer than that is seen. If exactly `k` sticks are seen, count the lineup.

The picture below does this for 3 sticks and `k = 2`. Each step fills one row.

<figure data-figure="every-lineup"></figure>

Three lineups count: 1 3 2, 2 1 3 and 2 3 1. Nothing is missed, because every order is there.

But `n` sticks have `n!` orders (`n × (n - 1) × … × 1`). For 12 sticks that is already 479 million. Each order takes a walk over `n` sticks, so this is O(n × n!) time and O(n) space. We need to count lineups in groups.

## Count by where the shortest stick goes

Take the shortest stick out of a lineup. It was shorter than all the others, so it never hid any of them. The others are seen, or not, exactly as before.

So build lineups the other way round: line up the other sticks first, and slip the shortest one in last. Only its own place matters. The picture below does this with 3 sticks.

<figure data-figure="slip-in"></figure>

There are two cases:

- **It stands first.** It is seen, so the lineup shows one more stick than before.
- **It stands behind another stick.** That stick is longer, so the short one is hidden. The number seen doesn't change. With `size` sticks in all, there are `size - 1` such places.

Write `ways[size][seen]` for the number of lineups of `size` sticks that show `seen` of them. The two cases add up to it:

`ways[size][seen] = ways[size - 1][seen - 1] + ways[size - 1][seen] × (size - 1)`

The actual lengths don't matter here, only which stick is longer. So we can add the sticks from longest to shortest, and each new one is the shortest yet. Filling in a grid of smaller answers like this is called dynamic programming.

The picture below fills the grid for 3 sticks. Watch the two cells each count is made from: both are in the row above, already final.

<figure data-figure="counts"></figure>

The last row says 2, 3 and 1. Those are the six lineups from before, grouped by how many sticks they show. With a fourth stick, the cell for two seen becomes `2 + 3 × 3 = 11`, the answer to the first example.

### Why nothing is missed or counted twice

Every lineup has exactly one shortest stick. Take it out and you get one smaller lineup and one place. Put it back in that place and you get the same lineup again. So each lineup is made once, from one smaller lineup, in one of the two cases.

The place count is where code slips. Using `size - 2` places behind the others forgets one. On `n = 5, k = 3` the count comes out far below the true 35.

### Cost

The grid has about `n²/2` cells, and each takes one multiplication and one addition. That is O(n²) time. Each row needs only the row before it, so the code keeps one row at a time, in O(n) space.

Only the columns up to `k` are ever needed. Stopping each row there gives O(n × k) time and O(k) space.

The counts soon pass what a 64-bit integer can hold. Take the remainder at every cell, not at the end.

These counts have a name: the unsigned Stirling numbers of the first kind.
