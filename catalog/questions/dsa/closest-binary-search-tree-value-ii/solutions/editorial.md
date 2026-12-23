## Measure every value, then sort by distance

One nearest value is easy to find: search for the target and remember the best value on the way down. The `k` nearest are harder, because they can sit in different branches of the tree.

The simplest way is to look at every node. Note how far each value is from the target, sort by that distance, and take the first `k`. The picture below does this on the third example, with target 18 and `k = 3`.

<figure data-figure="measure-all"></figure>

This is correct, because every value is measured. Sorting `n` values takes O(n log n) time, and the notes take O(n) space. But the tree was already in order, and this throws that order away and sorts again.

### The shortcut that fails

It is tempting to search for the target and keep only the values on that path. Watch what the search never enters.

<figure data-figure="path-misses"></figure>

It returns 20, 9 and 14, but 23 is nearer than 9. A search path holds one node per level, and a near value can hang off the other side of it. `path-only-trap` catches the same mistake.

## Sorted values, then the best window of k neighbours

A search tree can be read out in sorted order with no sorting. Finish a node's left side, write the node down, then do its right side. This is called an in-order walk. A stack holds the nodes whose left side is still being read, so a long chain of nodes can't overflow the call stack.

Watch the row of values fill from smallest to largest.

<figure data-figure="walk-in-order"></figure>

In sorted order, the `k` nearest values always sit side by side. Suppose we picked 14 and 23 but skipped 20 between them. A value between two others is always nearer to the target than at least one of them, so swapping it in would do better.

So the answer is one window, a run of `k` neighbours. The only question left is where it starts.

Compare a window with the next one, one place to the right. They share all but two values: the first value leaves, and the value just after the window joins. Whichever of the two is nearer to the target tells us which window is better.

One comparison also settles many other windows. If the value that joins is nearer, the best window is further right. If the value that leaves is nearer, the best window is this one or an earlier one. So look at the middle window each time and cross out one side. This is a binary search over the starting positions.

<figure data-figure="pick-window"></figure>

Three comparisons are enough to choose among six windows.

### Why nothing is missed

Take a value that joins and is worse than the one that leaves. Every later window lacks the value that leaves, and holds the one that joins or something bigger. Swapping the value that leaves back in would bring that window nearer, so no later window is best. The other case is the same argument in the other direction.

Two mistakes break this. Taking the `k` values from the target upward ignores near values just below it. On `one-side-trap` it returns 7 and 20, but the answer is 5 and 7. And the comparison must use the value just after the window, not the window's own last value. Otherwise it isn't comparing two windows.

### Cost

The walk puts each node on the stack once and takes it off once, so it is O(n) time. The search takes O(log n) comparisons, and copying out the window takes O(k). The walk is the largest part, so the total is O(n). The sorted values take O(n) space, and the stack is never larger than that.
