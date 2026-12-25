## Try every assignment

The nearest factory isn't always the right one, because its room may be needed by another robot. So one robot's choice changes what is left for the others.

The simplest way is to try them all. Take the robots one at a time, and send each to every factory that still has room. A plan costs the walks added together, and we keep the cheapest.

Step through the picture, which runs the first example. Purple is the box being filled, and blue is the box below it. Watch the two orange boxes near the end.

<figure data-figure="every-plan"></figure>

Every plan within the limits is tried, so the answer can't be missed. But the orange boxes are the same question, worked out twice. With 100 robots, almost all the work is repeats like that.

With `n` robots and `m` factories there can be m^n plans. That is O(m^n) time, and O(n + m) space for the calls and the room left.

## Blocks of neighbours with dynamic programming

First, see how the nearest-factory idea fails on the first example.

<figure data-figure="nearest-first"></figure>

Robots 5 and 6 walk past each other. The one further left goes to the factory further right, and the other way round. Call those walks crossed.

Swapping the two factories never makes the total larger, wherever they all stand. Here it saves the stretch both robots covered. So we can uncross every pair of walks and still have a cheapest plan.

With no walks crossed, a factory never skips a robot standing between two of its own. Put the robots and the factories in order along the road. **Each factory then repairs a block of neighbouring robots, or nobody.**

That leaves one small question: how many robots does each factory take? Let `best[i]` be the least walking that repairs the first `i` robots with the factories opened so far. When we open a new factory, it takes the last `k` of those robots, for each `k` up to its limit. The robots before them are already paid for in `best[i - k]`.

Step through the picture on the first example. Blue is the block this factory takes, and orange is the robots before it. The arrow in the grid adds the blue walks to the orange box.

<figure data-figure="blocks"></figure>

Each row of the grid is `best` after one more factory. The code keeps only two rows, the one it reads and the one it fills.

### Why nothing is missed

The last factory opened takes some number of robots, from none up to its limit. We try every one of those. Whatever it takes, the robots before its block should be repaired as cheaply as possible, and that total is already in the row above.

Read the row above, never the one being filled. Otherwise one factory could take two blocks and go past its limit. Taking nobody matters too, so the new row starts as a copy of the old one.

Sort both lists. If only the robots are sorted, `robot = [0, 100]` with `factory = [[100, 1], [0, 1]]` gives 200, but the answer is 0.

### Cost

For each of the `m` factories we fill `n` boxes, and each tries at most `n` block sizes. The walks are added up as the block grows, so each size takes constant work. That is O(n^2 * m) time, and sorting adds little beside it. The sorted copies and the two rows take O(n + m) space.

The total can reach 200 billion, so it needs a 64-bit integer.
