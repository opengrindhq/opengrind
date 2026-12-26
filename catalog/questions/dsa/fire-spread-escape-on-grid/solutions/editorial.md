## Check every burning cell

The fire moves while the person moves, so a cell that is safe now may be burning when they get there.

So we need one number for each cell: its **fire time**, the second it catches fire. The person may enter a cell only if they arrive before that second.

Nothing blocks the fire. So a cell's fire time is the number of steps to the nearest burning cell: how many rows apart they are, plus how many columns apart. The simplest way to find the nearest one is to measure them all.

The picture below does this for the first move of the first example, one neighbour at a time. Watch the two distances and which one is smaller.

<figure data-figure="scan"></figure>

This is correct. But with F burning cells, every check costs F steps, and the person may look at most of the grid. That is O(N·M·F) time. In a grid of 400 by 400 with a full row burning, it is 400 steps for each check. The person's grid of arrivals takes O(N·M) space.

## Work out the fire first, then the person

The fire doesn't care where the person is. So all the fire times can be worked out first, in one spread.

Put every burning cell in a queue, a line where cells join at the back and leave from the front. Take the front cell off. Each neighbour with no fire time yet burns one second later, and joins the back.

The picture below runs this on the first example, one second per step. Watch the queue: every 1 is in it before any 2.

<figure data-figure="spread"></figure>

So cells leave the queue in order of fire time. That is why the first fire time a cell gets is the right one. A cell taken off later burns no sooner, so it can't bring the fire earlier. Searching outward like this is called breadth-first search. With many starts, it is multi-source breadth-first search.

Now search outward from the person in the same way. There is one extra rule: enter a cell only when the arrival is smaller than its fire time. The picture below walks the first example.

<figure data-figure="walk"></figure>

### Why the first escape cell is the quickest

Cells leave the person's queue in order of arrival too, so the first escape cell to come off has the smallest arrival.

Nothing is lost by keeping only the first arrival at a cell. The fire only spreads, so any route that is still open to a late person is open to an early one. When the queue runs out with no escape cell, the answer is -1.

### Where it goes wrong

It is easy to let the person in when the two times are equal. The picture below does that on test `burn-at-arrival`.

<figure data-figure="same-second"></figure>

Two other slips are common. Treating only the first burning cells as closed fails on `ignored-fire-trap`: every escape cell there burns at second 1, just as the person arrives. Counting corners as escape cells fails on `all-corners`, where every cell is a corner.

With no fire at all, no cell gets a fire time. So give each one a value larger than any arrival, such as N·M + 1.

### Cost

Each cell joins each queue at most once, and checks four neighbours when it leaves. So the time is O(N·M), however many cells burn. The two grids and the queue hold at most N·M cells each, so the space is O(N·M).
