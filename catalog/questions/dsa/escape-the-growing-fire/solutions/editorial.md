## Try every wait in turn

You and the fire move at the same time, so a cell that is open now may be burning when you get there. That makes it hard to plan a route.

But the fire doesn't care what you do. So we can work out its times first. Write 0 in every burning cell. Then, minute by minute, let the fire enter each new cell beside it, and write that minute there.

The picture below does this on the first example. Watch the number the start cell gets.

<figure data-figure="fire-times"></figure>

Now fix a wait and walk. Spread out from the start, one step at a time, and note the minute you arrive at each cell. Enter a cell only if you get there before the fire does. Getting somewhere early never hurts, because the fire only grows. So the first arrival at each cell is the only one we need.

Try a wait of 0, then 1, then 2, and stop at the first wait that fails. The next picture shows each of those walks.

<figure data-figure="each-wait"></figure>

Waiting 2 minutes fails at the second cell of the bottom row. You would arrive at minute 5, and so would the fire. A tie is too late there.

### Cost

One walk looks at each cell once, which is O(m n). There can be as many waits to try as there are cells, so this takes O((m n)²) time. With 20,000 cells and a fire shut in by walls, no wait ever fails, and we do 20,000 walks. That is too slow. The two grids take O(m n) space.

## Binary search on the wait, with a walk for each guess

A longer wait makes you later at every cell, while the fire's times stay the same. So if a wait fails, every longer wait fails too. If a wait works, every shorter one works, because the same route is then earlier everywhere.

So the waits that work all come first, and the ones that fail come after them. One walk tells us which side a wait is on, and that settles everything on that side.

First check the two ends. If a wait of 0 fails, return -1. If a wait of 10^9 works, return 10^9. Otherwise the answer lies between 0, which works, and `m * n`, which fails. No fire time is as large as the number of cells, so waiting that long is no better than waiting forever.

Then try the wait halfway between. If it works, move `low` up to it. If it fails, move `high` down to it. The picture below runs this on the same grid. Watch the two colours close in until they touch.

<figure data-figure="halve-waits"></figure>

Halving what is left like this is called binary search. The walk, which visits cells in order of their distance, is a breadth-first search.

### The same minute at the safehouse

The safehouse has its own rule: arriving together with the fire is fine. The picture below shows `trap-exact-arrival`, a grid where only that rule lets you through.

<figure data-figure="same-minute"></figure>

A walk that wants you strictly first at every cell returns -1 here. The answer is 0. The opposite slip is to allow a tie at every cell. That returns 2 on the first example, where the answer is 1.

### Cost

Each guess halves the waits left, so there are about log₂(m n) walks. For 20,000 cells that is about 15, and each walk is O(m n). The total is O(m n log(m n)) time. The fire times and the arrivals take O(m n) space.
