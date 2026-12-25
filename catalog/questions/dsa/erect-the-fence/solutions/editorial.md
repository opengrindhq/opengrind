## Test every line through each tree

You can see at a glance which trees a tight fence touches. Code only has coordinates, so it needs a test for one tree at a time.

Here is one. Draw a straight line from the tree to some other tree. If no two trees are on opposite sides of that line, the fence can run along it. So the tree is on the fence.

A small sum says which side a tree is on. Take the line from `p` to `q`, and any tree `r`:

`(q.x - p.x) * (r.y - p.y) - (q.y - p.y) * (r.x - p.x)`

The sum is above 0 when `r` is left of the line, below 0 when it is right, and 0 when it is on the line. It is called the cross product.

The picture below takes the trees of the fourth example in turn. Watch the row of numbers: a line works when the row has no mix of blue and orange.

<figure data-figure="every-line"></figure>

A single tree has no partner to draw a line to, so the code returns it straight away.

There are `n` trees with up to `n` partners, and each line is checked against all `n` trees. That is O(n³) time. The numbers for one line take O(n) space. With 3,000 trees it can reach billions of checks, which is far too slow.

## Sort, then build the lower and upper chains

Each line above is tested from scratch. Instead, follow the fence itself. Walk along the bottom of the garden from left to right, keeping a path of trees. Going that way round, a fence with no dents never turns right.

So what does a right turn tell us? The picture below shows one.

<figure data-figure="cut-corner"></figure>

A right turn means the middle tree is above the straight line between its two neighbours. It can't be on the lower side, whatever comes later, so drop it.

The turn uses the same sum. For the trees at `(0, 1)`, `(1, 4)` and `(2, 3)` it is 1 × 2 − 3 × 2 = −4, below 0, so a right turn.

Sort the trees by `x`, then by `y`. Before a new tree joins the path, test the turn at the last tree. On a right turn, drop that tree and test again, because the tree before it may now turn right too. The path is a stack: trees join and leave only at its end.

That gives the lower side. The same walk backwards, from right to left, gives the upper side. The picture below runs both, and crosses out what each walk drops.

<figure data-figure="two-walks"></figure>

The answer is every tree left on either side. The two end trees are on both, so remove repeats. This method is called Andrew's monotone chain, and the fence is the convex hull of the trees.

### Why nothing is missed

A dropped tree lies strictly above a line between two other trees, so it was never on the lower side. When the walk ends, the path has no right turns left. It has no dents, and no tree is below it. The upper side works the same way, turned upside down.

The trap is the straight turn, where the sum is 0. The middle tree is on the line itself, so the fence touches it. Drop it, as many versions of this method do, and the test `edge-midpoints` fails: four trees in the middles of a square's sides go missing.

### Cost

Sorting takes O(n log n) time. In each walk, a tree joins once and is dropped at most once, so the walks take O(n). The total is O(n log n) time. The sorted trees and the two paths take O(n) space.
