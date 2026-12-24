## Mark every moment

Every worker has breaks, but a break counts only when all the other workers are on one too. So no single worker's list gives the answer.

The simplest plan ignores who is who. Take the line of time from the earliest start to the latest end. For every block, mark each unit of time it covers. A unit nobody marked is free for everyone, so each run of unmarked units is one stretch of the answer.

The picture below runs this on the second example, one block at a time. Watch what is still zero after the last block.

<figure data-figure="mark-units"></figure>

It is correct, because it checks every unit. The runs it finds always lie between two blocks, because the line starts and ends with busy time.

The trouble is the length of the line. Two blocks, `[0, 1]` and `[99999998, 100000000]`, already need 100 million units. With W workers and a time span of T, this takes O(W × T) time and O(T) space. The work should depend on how many blocks there are, not on how long the day is.

## Sort the blocks and merge them

Between two neighbouring starts or ends, nothing changes. So we only need to look at the blocks themselves. The question is when a gap can be trusted.

The picture below has three workers. One worker's break is shaded first, then the part of it that is free for everyone.

<figure data-figure="open-gap"></figure>

That is the insight. If we read all the blocks by start time, one number says whether a gap is open: the latest end so far. When the next block starts after it, every earlier block has ended, and every later one starts even further right. Nothing can fill that gap.

So put every worker's blocks in one list, sorted by start, and walk through it once. Keep the busy time joined so far:

- **The block starts at or before the end of the busy time.** There is no gap. The end becomes the later of the two ends.
- **It starts after that end.** The time between them is free for everyone, and a new stretch of busy time begins.

The picture below walks the same three workers. The red line shows how far the busy time reached before each step. Watch which side of it the next block starts on.

<figure data-figure="walk"></figure>

The code keeps the joined busy blocks in `merged`, and reads the gaps between neighbours once the walk is over. They are the same gaps the picture shades on the way.

### Keep the later end

A short block can lie inside a long one. Then the busy time must keep the long block's end. The picture below copies the new end instead, on `[[1, 10], [2, 3], [5, 6]]`.

<figure data-figure="copied-end"></figure>

Touching blocks are the other slip. With `[[1, 3, 3, 5]]`, the second block starts exactly where the first ends. Compare with `<=`, so they join. With `<`, the answer would hold `[3, 3]`, a gap of no length.

### Cost

With N blocks in all, sorting takes O(N log N) time. The walk looks at each block once, which adds O(N). The sorted list and the joined blocks take O(N) space.

### Using the order we already have

Each worker's list is already in order, and the sort ignores that. A min-heap, a structure that hands back its smallest item, can hold the next block of each worker. Take the block with the earliest start, then add that worker's next one. The walk stays the same. This takes O(N log W) time, and the heap holds only W blocks. It helps when there are few workers with long lists.
