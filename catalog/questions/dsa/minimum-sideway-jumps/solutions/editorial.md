## Fewest jumps to stand in each lane

Walking is free, so the only question is which lane to jump to. The hard part is that the choice is made before you know what it costs.

The picture below shows a shortcut going wrong. It walks until a rock is right ahead, then jumps to the lowest-numbered lane that is clear both here and at the next point. Watch the first jump, to lane 1, which has a rock at point 2.

<figure data-figure="lowest-lane"></figure>

The simple fix is to try every trip. Each jump has up to two lanes to choose from, so the number of trips can double at every rock. That is far too many for a road of 500,000 points.

### What two trips have in common

Look at the last step of that picture again. Both trips end up in lane 1, one with 3 side jumps and one with 2. From there the road ahead is the same for both. So the trip with 3 can never catch up, and we can forget it.

That holds for any two trips that meet at the same point in the same lane. Only the cheaper one matters. There are three lanes, so three numbers are enough: the fewest side jumps to stand in each lane at the current point.

At point 0 they are 1, 0 and 1. To move them forward one point:

1. **Block.** A lane with a rock can't be stood in. The code gives it `inf`, a number bigger than any answer.
2. **Walk.** Every other lane keeps its number, because walking is free.
3. **Jump.** Find the smallest number at this point, `best`. Any clear lane can be reached from there for `best + 1`, if that is less than what it has.

Step through the picture on the same road. Each point fills one column. Watch what happens in a lane just after its rock.

<figure data-figure="three-counts"></figure>

Nobody can walk out of a rock, so that lane has to be entered from the side. That is the only time a jump changes a number.

### Why nothing is missed

The frog gets into a box in one of two ways: it walks in, or it jumps in from the same column. Walking keeps the number. A jump adds 1, so the best jump starts from the smallest number there. Both ways are tried, so each number really is the fewest.

Keeping the best result for each state the frog can be in, and building the next ones from them, is called dynamic programming.

The order matters. `best` must be found after the rock's lane is blocked. If it is found before, the frog can jump out of a rock. On `[0, 2, 1, 3, 0, 2, 3, 0]` that mistake returns 2, but the answer is 3.

### Cost

Each point looks at three lanes a fixed number of times, so the time is O(n). Only three numbers are kept, so the space is O(1).
