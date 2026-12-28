## Check every rectangle

One block of 1s hides many rectangles. A 2 by 2 block holds nine: four single cells, four strips and the block itself. We have to count them all, each one once.

The simplest way is to try them all. Pick a top and a bottom row, then a left and a right column. To check a rectangle fast, first build a table of running counts: how many 1s lie above and to the left of each point. Four lookups in it give the number of 1s in any rectangle. If that number equals the area, the rectangle is all 1s.

The picture below walks the fourth example, one band of rows at a time.

<figure data-figure="every-band"></figure>

It is correct, because no rectangle is skipped. But a 150 by 150 grid has about 128 million of them. That is O(m²n²) time and O(mn) space.

## Column heights and a monotonic stack

We need to count many rectangles at once. So group them by their bottom-right corner. With the corner fixed, each top-left cell that works is one rectangle.

<figure data-figure="one-corner"></figure>

How high can a rectangle go? For each column, count the 1s that run straight up from the current row. A 1 adds one to the height from the row above. A 0 sets it back to 0.

<figure data-figure="column-heights"></figure>

A rectangle can only be as tall as its shortest column. So go left from the corner and find the nearest column that is shorter. **It splits the cells that work into a new block, and a count we already have.**

<figure data-figure="split"></figure>

- **After the shorter column,** every column is at least as tall as the corner's. Any left edge goes with any top, so the count is height × width.
- **At the shorter column or before it,** the rectangle passes through that column. Cut it off there and it ends at that column. Stretch it back and it still fits, since every column in between is taller. So the count is the one we stored for that column.

If no column is shorter, the block reaches the left side of the grid and nothing is carried.

### Finding the shorter column

Keep a stack of the columns that can still stop a later corner. When a corner arrives, pop every column that is not shorter. Those are finished: a later corner meets this one first, and it is no taller. The column now on top is the nearest shorter one.

Heights on the stack always rise from bottom to top, so this is called a monotonic stack. In the picture below, watch the last row, where the counts carry over.

<figure data-figure="walk"></figure>

### Why it's correct

Every rectangle has one bottom-right corner, so it is counted there and nowhere else. At that corner its left edge is either after the shorter column or not, so it falls in exactly one of the two parts.

Three slips break this:

- **Carrying from the column next door,** not from the nearest shorter one. If that neighbour is taller, some of its rectangles are too tall to stretch. On the fourth example, adding just the corner's height to the neighbour's count returns 28. The answer is 23.
- **Leaving out the carried count.** The same example then returns 19.
- **Not setting a height back to 0.** On a single column of 1, 1, 0, 1, the code returns 8. The answer is 4.

### Cost

In each row, a column goes on the stack once and comes off at most once. So this is O(mn) time, about 22,500 corners for the largest grid. The heights, the counts and the stack hold one entry for each column, so it is O(n) space.
