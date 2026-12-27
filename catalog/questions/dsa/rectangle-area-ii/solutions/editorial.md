## Sweep the x edges and merge the y ranges

One rectangle's area is width × height. The trouble is overlap: two rectangles can cover the same place, and it must count once.

We could look at every unit square and count the covered ones. That is correct, but the plane can be 10^9 wide and 10^9 high. That is 10^18 squares, far too many. We could also add the areas and take off the overlaps. But with 200 rectangles, overlaps overlap each other, and there are far too many groups to correct for.

So let's cut the odd shape into parts that are easy to measure. The picture below shows where to cut.

<figure data-figure="cuts"></figure>

Nothing changes between two neighbouring cuts, because no rectangle starts or ends there. Every rectangle that is in the strip crosses it from side to side. So the covered part has the same height all the way across. We only need two numbers for each strip: its width and its covered height.

The picture below adds up the strips, left to right. Watch the purple part, where two rectangles overlap. It turns green once, like everything else.

<figure data-figure="strips"></figure>

Moving across the plane and stopping only where something changes is called a sweep line.

### Finding the covered height

It is tempting to add the heights of the rectangles in the strip. The picture below does that. Watch the second strip.

<figure data-figure="double"></figure>

The heights add up to 10 in a strip where only 7 is covered. We are back to counting shared parts twice.

Instead, treat each rectangle in the strip as a range of heights, from its bottom to its top. Sort the ranges by their bottom. Then walk through them and keep one block, with a bottom and a top:

- If the next range starts at or below the block's top, it joins. The top becomes the higher of the two tops.
- If it starts above the top, there is a gap. Add the block's height, and start a new block.

After the last range, add the last block too. The picture below does this for every strip that has a range in it. Each column is one range, and the green band is the block.

<figure data-figure="heights"></figure>

### Why it is right

The strips cover the plane between the first and last cut, and they don't overlap. So adding them misses nothing and counts nothing twice.

Inside a strip, the sorting makes it safe to finish a block at a gap. Every later range starts at least as high as this one, so none can reach back into the gap.

The higher of the two tops matters. In the strip with four ranges, 1 to 3 lies inside the block 0 to 4. Taking its top would pull the block down to 3. The test `nested-frames` catches this.

### Cost

There are at most `2n` cuts, so fewer than `2n` strips. Each strip looks at all `n` rectangles and sorts the ranges it finds. That is O(n² log n) time. For 200 rectangles, it is under 80,000 rectangle checks, plus the sorting. The cuts and one strip's ranges take O(n) space.

One strip can be 10^9 wide and 10^9 high, so multiply in 64 bits. In JavaScript, use `BigInt`, since a plain number loses digits past about 9 × 10^15.
