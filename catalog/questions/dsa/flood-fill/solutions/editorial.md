## Sweep the grid until nothing changes

Having the right colour is not enough. A cell counts only if a path of that colour joins it to the start, and the path may wind.

The simplest way needs no path. Mark the starting cell. Then scan the whole grid, and mark every cell of the old colour that shares a side with a marked cell. Scan again until a full scan marks nothing. Then recolour the marked cells.

The picture below runs this on the fourth example, one full scan at each step. Watch how few cells the later scans add.

<figure data-figure="sweep"></figure>

The first scan marks four cells. After that, the region grows up and to the left, against the scan's direction. Each scan then adds one cell, and the last adds none.

It is correct, because it stops only when nothing outside the region touches it. But every scan looks at all `m × n` cells. With `p` scans, that is O(m × n × p) time, and a long winding region can need hundreds of scans. The marks take O(m × n) space.

## Walk the region with a list of cells

The scans waste their time far from the region. A cell can only join by sharing a side with a cell already in it. So when a cell joins, look at its four neighbours once, and never look round it again.

Keep a list of the cells whose neighbours we haven't checked yet. Recolour the starting cell and put it on the list. Then take a cell off. Each neighbour that still has the old colour is recoloured and goes on the list. When the list is empty, the region is done.

We take the newest cell first, so the list is a stack, and the walk is a depth-first search. Taking the oldest first would be a breadth-first search, and it fills the same cells.

The picture below runs this on the same example, one cell taken off at each step. Watch the 1 at the bottom left. It touches the region only at a corner, so nothing ever adds it.

<figure data-figure="walk"></figure>

### Why it is correct

Every cell added shares a side with a region cell and has the old colour, so nothing wrong is changed. Nothing is missed either. Follow any path of the old colour from the start: each cell on it is looked at when the one before comes off the stack.

The new colour is also the mark. A recoloured cell no longer has the old colour, so it can't be added twice. That is why we recolour a cell when it goes on, not when it comes off.

This breaks when the start already has the new colour. Recolouring then changes nothing, so cells keep adding each other for ever. The third example catches it. Return the picture at once in that case.

Two near-misses walk the wrong cells. Looking only right and down fails `start-in-middle`, where the region also reaches up and left. Looking at diagonals fails `diagonal-only`, where two 1s meet only at a corner.

### Cost

Each cell goes on the stack at most once and checks four neighbours, so this is O(m × n) time. The stack can hold a large part of the region, so space is O(m × n) in the worst case.

The same walk can be written as a function that calls itself on each neighbour. On a long winding region, that puts one call per cell on the call stack, which can overflow. A stack of our own avoids that.
