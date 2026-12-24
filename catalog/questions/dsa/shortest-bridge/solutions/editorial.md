## Search from each cell separately

A bridge is a path of water cells from one island to the other. We want the shortest, but we don't know which cell of the island it starts beside.

Start by finding one of the islands. Read the grid until the first land cell. From there, keep stepping to the land beside it until no new land turns up. The picture below does this on the third example. Rows and columns count from zero.

<figure data-figure="collect"></figure>

Now try each cell of that island as the start. Search outward through water, one step at a time, counting the water cells changed. Stop at the first step onto the other island, and keep the smallest count over all starts.

In the picture below, each step is one full search. Watch how much of the water every search covers again.

<figure data-figure="each-start"></figure>

The first cell found gives 3, but the one beside it gives 2. So one start isn't enough, and trying them all is correct.

It is slow, though. Call the island's size a. Each of the a searches can cover the whole grid, so the time is O(a × n²). On a 100 by 100 grid, an island of thousands of cells means tens of millions of steps. Only one search is held at a time, so the space is O(n²).

## Search outward from the whole first island at once

We only want the best start, not a count for each one. Every cell of the first island is land already, so standing on any of them costs 0. So start from all of them together, in one search.

Keep a queue, a line where cells join at the back and leave from the front. Put the whole first island in it with count 0. Take the front cell off. Each unreached water cell beside it costs one more change, so it gets a count one higher and joins the back. Searching in this order is called breadth-first search. With many starts, it is multi-source breadth-first search.

The picture below runs it on the same grid. Watch the colours in the queue: orange for 0, blue for 1, then pink for 2, always in that order.

<figure data-figure="spread"></figure>

The search ends at the first step onto land that has no count. All of the first island has one, so this land is the other island.

### Why the first landing is the shortest bridge

The queue starts with only zeros. Taking off a cell with count d adds cells with count d + 1 at the back. So cells leave the queue in order of their count.

Suppose a shorter bridge existed. Its last water cell would have a smaller count, so it would have come off earlier, and the search would have stopped there.

### Two easy mistakes

Return the count of the cell you step from. The cell you land on is land already, so it needs no change. Adding one for it gives 2 on test `tiny-diagonal`, where the answer is 1.

Collect the whole first island before the search begins. If only its first cell has a count, the search meets the next cell of the same island and takes it for the other one. On `left-edge-pair` that returns 0, but the answer is 4.

### Cost

Each cell joins the queue at most once, and checks four neighbours when it leaves. So the time is O(n²). The counts and the queue hold at most one entry for each cell, so the space is O(n²).
