## Add up every ball's walk for each box

One target box is easy. The question asks for every box, and the balls start again from the same places each time.

So take one target at a time. A ball in box `j` needs `|i - j|` moves to reach box `i`. Balls never block each other, so the fewest moves for box `i` is the sum of those walks.

The picture below runs this on `boxes = "011010"`. Each step fills one row of the grid: the walk of every ball to that target, then the sum.

<figure data-figure="every-walk"></figure>

It is correct, but it measures every ball again for every box. With n boxes, all holding balls, that is n × n walks: O(n²) time, or 4 million walks for 2,000 boxes. The ball positions and one row of walks take O(n) space.

Now read down any column of the grid. Each walk differs from the one above it by exactly 1. We already had almost everything we needed.

## Shift the target one box at a time

Move the target one box to the right. A ball that is now behind the target must walk one step more. A ball that was ahead now walks one step fewer. How far away it is makes no difference.

The picture below moves the target from box 1 to box 2. Watch the ball in box 1, which falls behind, and the ball in box 2, which the target lands on.

<figure data-figure="one-shift"></figure>

So the new cost needs only two counts: `left`, the balls behind the new target, and `right`, the balls in it or ahead of it.

`new cost = old cost + left - right`

The counts are cheap to keep as well. When the target reaches box `i`, only box `i - 1` falls behind. If it holds a ball, `left` goes up by 1. Every other ball is on the right, so `right = total - left`.

Box 0 has no box before it, so measure it in full: a ball in box `j` walks `j` steps. The picture below does the rest of the same example.

<figure data-figure="two-counts"></figure>

This is a prefix sum at work: `left` is a count of everything before the current position, carried along instead of counted again.

### Why it is right

Box 0's cost is measured directly. After that, every ball is either behind the new target or not, so it is counted once, in `left` or in `right`. Its walk changes by exactly the step it is given. So if one box's cost is right, the next one is too.

### The slip to avoid

The order inside the loop matters. Box `i - 1` must be counted before `left` is used. In the picture below, the code counts it afterwards. The ball just behind the target is then treated as still ahead, and its step is taken away when it should be added.

<figure data-figure="late-count"></figure>

One such ball makes the cost 2 too low, and every later cost builds on it. The test `two-touching`, `boxes = "10"`, shows it at once: this code returns -1 for box 1, and no box can cost less than 0.

### Cost

One pass finds the balls and box 0's cost, and one more visits the other boxes with constant work at each. That is O(n) time. The answer list takes O(n) space, and beyond it only a few numbers are kept.
