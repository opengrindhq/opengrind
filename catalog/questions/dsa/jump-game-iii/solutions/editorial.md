## Try every chain of jumps

Each cell gives you two choices, right or left. Neither one is sure to be the good one, and a jump can take you back to a cell you have already left.

The simplest way is to try everything. From a cell, try the right jump and follow it as far as it goes. If that fails, come back and try the left jump.

A chain needs a limit, or it could go round in a circle forever. The limit is `n - 1` jumps for a row of `n` cells. A shortest chain to a zero never stands on a cell twice, because the part in between could be cut out. So it stands on at most `n` cells.

The picture below runs this on the last example. Watch the starting cell, 3.

<figure data-figure="chains"></figure>

The answer is right, because no short chain is skipped. But the search bounces between cells 3 and 5 until the jumps run out, and each time it starts again from nothing.

Every jump can double the number of chains, so this is O(2^n) time. The chain being followed takes O(n) space.

## Visit each cell once

Look at what happens when a chain comes back to a cell. The jumps out of a cell depend only on its value, not on how you got there. So a second visit can lead nowhere the first one didn't. One visit to each cell is enough.

So mark each cell the first time a jump lands on it. Keep a list of marked cells that are still waiting to be looked at, called `frontier` in the code. Then repeat:

- Take a cell from the list. If it holds 0, return `true`.
- If not, work out where its two jumps land.
- Mark each landing cell that is inside the row and has no mark, and add it to the list.

The picture below runs this on the same example. Watch cell 4: its left jump lands on a marked cell, so nothing is added.

<figure data-figure="walk"></figure>

This is a graph search: the cells are the nodes and the jumps are the links. The code takes the newest waiting cell first, which is depth-first search. Taking the oldest first would be breadth-first search. Both are right here, because we only ask whether a zero can be reached.

### When the list runs out

The picture below runs the second example, which has no zero. Cell 4 can be reached from cell 1 and from cell 3, but it waits only once.

<figure data-figure="runs-out"></figure>

### Why it's correct

A cell gets a mark only when a real jump lands on it, so `true` is never wrong. If the list runs out, both jumps of every marked cell have been looked at. All of them landed on marked cells or outside the row. No chain can leave the marked cells, and none of those holds a zero, so `false` is right too.

A zero somewhere in the row is not enough. In `island-without-zero`, cell 3 holds a zero, but no chain from the start lands on it.

Check both ends of the row. In Python a negative index reads from the end of the list, so a left jump past cell 0 finds a cell that isn't there. On `wrap-around-trap`, that mistake returns `true`, and the answer is `false`.

### Cost

Each cell joins the list at most once, and each look checks two landings. That is O(n) time. The marks and the list take O(n) space.
