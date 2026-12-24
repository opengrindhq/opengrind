## Check every edge against every building

A building can hide behind another one, and come into view only when the taller one ends. So no building's own height tells us where the outline goes.

One thing is certain. Between two edges, no building starts and none ends, so the outline stays level. It can change only at a left or right edge.

So collect every edge, in order. At each one, look through all the buildings for the tallest one standing there. Record a key point when that height differs from the last one. A building stands at `x` when `left <= x < right`: at its right edge it is already gone.

The picture below runs this on the first example. Watch the grid: every edge goes through the same buildings again.

<figure data-figure="every-edge"></figure>

This is correct, because no edge and no building is skipped. But 10,000 buildings have up to 20,000 edges, and each edge checks all 10,000 buildings. That is 200 million checks, or O(n²) time. The edges take O(n) space.

## Sweep the edges with a max-heap

From one edge to the next, almost nothing changes. One building starts, or one ends. We should keep the buildings we have met, and not look for them again.

At each edge we need only one thing from them: the tallest that still stands. A max-heap, a collection that always has its largest item in front, gives us that. We order it by height, and keep each building's right edge beside its height.

Now sort all the starts and ends together and go through them from left to right. At each edge `x`:

1. Pop the front while its right edge is at or before `x`. It has ended.
2. If a building starts here, push it.
3. Read the front's height. If it differs from the last key point, record a new one.

The ground goes in first, with height 0 and no end. So the heap is never empty, and a gap between buildings gives height 0 by itself. Moving along a line and handling its events in order is called a line sweep.

The picture below runs it on the same example. Watch the building of height 3. It ends at `x = 4`, but it stays in the heap, in grey, until it reaches the front at `x = 6`.

<figure data-figure="sweep"></figure>

### Why the front is right

After the popping stops, the front started at or before `x` and ends after it, so it stands here. Every other building standing at `x` is in the heap too, because only ended ones are popped. The front is the tallest in the heap, so none of them is taller.

An ended building may sit behind the front for a while. That does no harm, since we read only the front. If it ever gets there, it is popped before we read.

### What goes wrong

- **Never popping.** On `[[0, 2, 9], [1, 5, 3]]`, the first building ends at 2. If it stays in front, the outline stays at 9 and the point `[2, 3]` is missing.
- **Popping only once.** At `x = 6` in the picture, two ended buildings reach the front, one after the other. Use a loop, not an `if`.
- **Recording at every edge.** On `[[0, 3, 4], [3, 6, 4]]` the second building starts where the first one ends, at the same height. The outline is level there, so 3 gets no point.
- **Wrong order at one position.** On those same two buildings, handling the end before the start drops the outline to 0 for a moment. At one `x`, take starts before ends, and the tallest start first. Sorting by `x` and then by negated height does this. The code also mends a second point at one `x`, but only as a guard: in this order it never happens.

### Cost

There are `2n` edges, and sorting them takes O(n log n). Each building is pushed once and popped at most once, at O(log n) each. So the total is O(n log n) time. The edges and the heap take O(n) space.
