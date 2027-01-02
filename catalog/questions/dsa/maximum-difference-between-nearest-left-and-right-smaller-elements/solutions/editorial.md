## Look both ways from each position

The nearest smaller value may be next door, far away, or missing. From one position alone, we can't tell how far to look.

So we go and look. Walk left from the position until a strictly smaller value turns up. Then do the same to the right. A side that runs out counts as 0. Take the difference between the two values, and keep the largest.

The picture below does this on the first example. Its grid has a row for each position, and blue cells are looks that found nothing smaller.

<figure data-figure="look-outwards"></figure>

This is correct, because the first smaller value on the way out is the nearest one. But look at column 3, which holds 9. Three different positions look at it, and it never helps any of them.

When all values are equal, every position looks at the whole array. For 100,000 positions that is about 10 billion looks. So this is O(n²) time, which is too slow. It uses O(1) space.

## Nearest smaller with a stack

Take the left side first, and walk left to right. Which earlier values are still worth keeping?

Say we passed 9 and now reach 2. Any later value larger than 9 is also larger than 2, and 2 is nearer. So 9 will never be a nearest smaller value again. **Once a value arrives, every earlier one that is at least as large can go for good.**

What stays always rises from oldest to newest. So at each position, we start from the newest kept value and take off everything that isn't smaller. The first one that is smaller is our answer. If nothing is left, the answer is 0. Then the current value joins the kept ones.

We only add and remove at the newest end, so the kept values form a stack. Because they always rise from bottom to top, it is called a monotonic stack.

In the picture below, watch the blue columns: they always rise from left to right. Then watch 2 take off two values and find 1 under them.

<figure data-figure="left-walk"></figure>

The right side is the same walk from the other end. It starts with an empty stack of its own.

<figure data-figure="right-walk"></figure>

Now every position has both of its values. One more pass takes the differences and keeps the largest.

<figure data-figure="differences"></figure>

### Why nothing is missed

A value comes off only when a nearer one, no larger, has arrived. So it could not have been the answer for anything later. The values left rise towards the top, so the first smaller one from the top is the nearest.

Three slips break this:

- **Keeping equal values.** Equal is not smaller, so take off values that are equal too. On `[3, 3]`, keeping them gives 3. The right answer is 0.
- **Reusing the stack.** If the right walk starts with the left walk's stack, it finds values from the wrong side. On a rising array from 1 to 8, that gives 0, and the right answer is 7.
- **Skipping a position with a missing side.** That side counts as 0. On `[9, 7, 4, 2]`, no position has a smaller value on its left, yet the answer is 7.

### Cost

One value may take many others off, so the loop inside a loop looks slow. But in each walk, a position goes on the stack once and comes off at most once. So the two walks and the last pass take O(n) time.

The stack and the two lists of values hold at most one entry for each position. That is O(n) space.
