## Try every rectangle

The ones can be anywhere, and one of them far from the rest can stretch the rectangle a long way. We don't know where the rectangle should start or end.

The simplest way is to try them all. A rectangle is four choices: top row, bottom row, left column and right column. For each one, count the ones inside. If it holds every `1`, its area is a candidate, and we keep the smallest.

The picture below runs this on the third example. That grid has a single row, so only the left and right columns change. Watch which rectangles turn green: those are the ones that count.

<figure data-figure="every-rectangle"></figure>

This is correct, because no rectangle is skipped. But a grid of `m` rows and `n` columns has about `m² × n² / 4` rectangles. For 1,000 rows and 1,000 columns that is about 250 billion, and each one is then counted cell by cell. The time is O(m³n³), and the space is O(1).

## Track the outermost ones

Look at a rectangle that holds every `1`, and at its top side. If its top row has no `1`, we can drop that row and lose nothing. So in the smallest rectangle the top side rests on a `1`, the highest one in the grid.

The same is true of the other three sides. The bottom sits on the lowest `1`, and the left and right sides sit on the leftmost and rightmost. Those four numbers settle the answer, and one pass over the grid finds them. This smallest rectangle is called the bounding box.

Keep the box around the ones met so far. At each `1`, move a side only if that `1` is outside it. The picture below does this on the fourth example. Watch which side moves at each step, and how far.

<figure data-figure="grow-to-each-one"></figure>

In the code, `min` and `max` make that decision. `top = min(top, i)` moves the top side only when row `i` is above it. At the first `1` all four sides jump to that cell.

### Why it is the smallest

Any rectangle that holds every `1` must reach the highest, lowest, leftmost and rightmost ones. So it covers at least our rows and our columns, and it can't have a smaller area. Ours holds every `1`, because no `1` lies beyond those four.

### Two near misses

The ones in the top and bottom rows don't settle the width. In the test `middle-row-sticks-out`, both of those rows have their `1` in column 2, but the middle row has one in column 0. Taking the width from the outer rows gives 3, and the answer is 9.

The height is `bottom - top + 1`, because both end rows count. Without the `+ 1`, a single `1` would have area 0.

### Cost

Every cell is read once, and each `1` takes constant work. The time is O(mn). We store only the four sides and a few sizes, so the space is O(1).
