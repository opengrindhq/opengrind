## Group the open cells, then combine

Each open cell needs a sum over everything it can't reach, and what it can't reach depends on the shape of the whole grid.

The direct way is to walk out from every open cell, find what it reaches, and add up the rest. That is right, but slow. A 200 by 200 grid has 40,000 cells. Walking the whole grid from each one is about 1.6 billion visits.

Most of that work repeats. Two joined cells can walk to each other, so they reach the same cells and miss the same cells. The picture below shows it on the last example.

<figure data-figure="same-view"></figure>

So the cells come in groups, and one group needs one number. If all open cells sum to `total` and the group sums to `part`, every cell in the group has remoteness `total - part`. A group of `size` cells adds `size × (total - part)` to the answer.

Now one walk per group is enough. First add up every open cell to get `total`. Then scan the grid. An open cell that isn't marked starts a new group. Walk that group, mark all of it, and add its product.

Watch the table called `seen` below. A whole group turns true at once, and the scan skips the rest of its cells.

<figure data-figure="scan"></figure>

The three products are 20, 28 and 23, and they sum to 71.

### Walk one group

A cell sees only its own four sides, and a group can bend and branch. So keep a stack, a pile where the last cell put on is the first taken off.

Take the top cell, add one to `size` and its value to `part`. Then mark each open side that isn't marked, and put it on the stack. When the stack is empty, the group is complete.

<figure data-figure="walk"></figure>

This is depth-first search, and each group is a connected component of the open cells. A queue would find the same groups in a different order.

Mark a cell when it goes on the stack, not when it comes off. In the first example, the 3 is still waiting on the stack when the walk reaches the 4 through the 2. Marked late, the 4 would put the 3 on again, and it would be counted twice.

### Why it's correct

Each group has one cell that the scan reaches first. Nothing has marked it, so a walk starts there. The walk follows every allowed move and no other, so it counts exactly that group, each cell once. Everything open outside the group is out of reach, and its sum is `total - part`.

The walk must look in all four directions. It can seem that down and right are enough, because the scan starts at the top left. The picture below shows a group where they aren't.

<figure data-figure="one-way"></figure>

### Cost

Time is O(n²). The sum and the scan each read every cell once. Each open cell goes on the stack once and looks at four sides.

Space is O(n²), for the `seen` table and the stack.

The answer can be about 4 × 10¹², when 20,000 cells of value 10,000 all stand alone. That doesn't fit in 32 bits, so Java and C++ need a 64-bit integer.
