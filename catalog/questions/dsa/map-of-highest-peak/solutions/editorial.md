## Measure every land cell to every water cell

Only the water has a fixed height, zero. We must raise the land as high as we can, and no two neighbours may differ by more than one.

So how tall can one land cell be? Walk to it from a water cell. The height starts at zero and gains at most one per step. If the walk takes 3 steps, the cell can be at most 3 high.

Every water cell sets such a limit, and all the limits must hold. The lowest one decides, and it comes from the nearest water. On an open grid, the steps between two cells are the rows apart plus the columns apart.

The picture below gives each land cell its lowest limit, on a map with two water cells. Rows and columns count from zero.

<figure data-figure="limits"></figure>

### Can every cell stand at its limit at once?

Yes. Take two neighbours, one of them 2 steps from its nearest water. The other can walk to the first in one step, then follow the same path. So it is at most 3 steps from water. Their heights differ by at most one, and that holds for any two neighbours.

No cell can go higher than its limit, so no map has a taller peak.

### Cost

Each land cell counts its steps to every water cell. With `w` water cells, that is O(m·n·w) time. If half of a 1000 by 1000 map is water, it makes 250 billion counts, which is too slow. The heights and the lists of cells take O(m·n) space.

## Spread outward from all water cells at once

The first approach starts from the land and searches for water. Turn it around: the water already knows its height, so let the heights spread out from it.

Which water should start? Suppose we pick only the first one. The picture below does that on the same map. Watch the cells beside the other water.

<figure data-figure="one-water"></figure>

The nearest water can be any of them, so all of them must start together.

Keep a queue, a line where cells join at the back and leave from the front. Put every water cell in it, at height 0. Take the front cell off. Each neighbour with no height yet can be at most one higher, so give it that height and add it at the back. This is breadth-first search. With many starting cells, it is called multi-source BFS.

In the picture below, watch the colours in the queue. Blue comes first, then orange, then pink, and they never mix.

<figure data-figure="spread"></figure>

### Why the first height is the right one

The queue starts with only cells of height 0. Taking off a cell of height `h` adds cells of height `h + 1` at the back. So cells leave the queue from lowest to highest.

The first cell to reach a neighbour is therefore the lowest one that touches it, and it sets the lowest limit. A cell that comes later can't lower it. That is why a height never changes once it is given.

### Why one pass over the grid isn't enough

It is tempting to skip the queue. Go through the map once from the top left, and give each land cell one more than the smaller of the cells above and to its left. On test `bottom-right-water`, the only water is in the last cell. Every land cell is filled in before that water is seen, so none of them gets a height it can use.

### Cost

Each cell joins the queue once, and looks at four neighbours when it leaves. That is O(m·n) time. The heights and the queue each hold at most `m × n` cells, so it is O(m·n) space.
