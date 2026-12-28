## Slide a window and drop robots from the left while it is too expensive

The cost of a block depends on its largest charge, and that changes as the block changes. A sum is easy to keep up to date. A largest value is not: when it leaves, which one is the largest now?

### Start with every block

The simplest way is to try every start. Add robots to the right one at a time, keeping the largest charge and the running total, and stop when the block goes over budget. Remember the longest block that fits.

It is correct, but each start reads many of the same robots again. For 50,000 robots there are about 1.25 billion blocks. That is O(n²) time in the worst case, which is too slow.

### One block that moves right

**Adding a robot never lowers a block's cost.** The largest charge can't fall, and both the count and the running total go up. So once a start is over budget for one end, it is over budget for every later end.

That means the left end never has to move back. Take in one robot on the right. While the block is over budget, drop its leftmost robot. What remains is the longest block that fits and ends there. This is called a sliding window.

A robot that is over budget alone empties the block. An empty block costs 0, so the next robot starts afresh.

The picture below runs this on the fourth example, with a budget of 16. The grid has a cell for every block: the row is its first robot, the column its last. Watch each step settle a whole column after one new robot.

<figure data-figure="window"></figure>

### The largest charge, without a search

The running total is easy: add the new robot's cost, and subtract the cost of each robot that leaves. The largest charge needs more care. Searching the block each time could cost as much as trying every start.

So keep only the charges that can still become the largest. Say a new charge is bigger than an earlier one. The new robot also stays in the block longer. So the earlier charge can never be the largest again, and we rule it out at once.

The charges still in line then go from largest to smallest. The first is the largest in the block. When its robot leaves, the next one is ready.

We add and remove at the back, and also remove at the front. A list open at both ends is a deque. One kept in order like this is a monotonic deque.

In the picture below, the green charges are the deque. Watch the 9 leave: the 7 behind it takes over, with no search.

<figure data-figure="waiting"></figure>

### Why nothing is missed

The left end moves only when the block is over budget, so each end gets its longest block. A charge is ruled out only when its robot leaves, or when a bigger charge arrives after it, so it can never be the largest again. So the front is always the true largest.

Forgetting to let the front leave breaks this. Take charges `[9, 1, 1, 1]`, running costs of 1 each and a budget of 12. If the 9 still counts after its robot has left, the answer comes out as 1. The last three robots cost 1 + 3 × 3 = 10, so the answer is 3.

Equal charges must all stay in line, because this deque holds charges and not positions. If two robots share the largest charge, one can leave while the other is still in the block.

### Cost

One new robot may rule out many charges, and the left end may move many times. But each charge enters the deque once and leaves at most once, and each robot leaves the block at most once. That is O(n) time in all. The deque can hold every charge in the block, so the space is O(n).

The cost can pass 200 trillion, so C++ and Java need 64-bit numbers for the total and the cost.
