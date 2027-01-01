## Look back for each update

Each update must be compared with the one just before it in time. But the input is in no order, so that update could be anywhere.

The simplest way is to go and find it. For each update, read the whole input. Among the updates of the same container with an earlier time, keep the latest one. If there is one, compare the two limits.

Keep two sets of container ids: those that rose and those that fell. A set is a collection that holds each value once. At the end, count the ids that are in both.

The picture below walks the last example, one update at a time. Green is the update being checked. Pink is the one just before it in time. Watch how far apart they can sit.

<figure data-figure="look-back"></figure>

This is correct, because every update meets exactly the one it must be compared with. But each of the `n` updates reads all `n` updates. That is O(n²) time. With 100,000 updates it means 10 billion reads, which is too slow. The sets hold at most one id for each container, so the space is O(n).

## Sort by container and time, then scan

All that time goes on searching for the update just before. So put the updates in an order where it is always next door.

Sort them by container first, then by timestamp. Now each container's updates sit together, oldest first. The update just before one in time is its left neighbour. If the left neighbour belongs to another container, this is the container's first update, and there is nothing to compare.

So one pass is enough. Keep two true-or-false flags, `rose` and `fell`, for the current container. Both start as false for each new container. When its updates end, count it if both flags are true.

The picture below shows the updates as given, and then in order. A blue limit is a rise and an orange one is a fall. A gray limit is a container's first, with nothing to compare. Watch the two flags when container 7 starts.

<figure data-figure="scan"></figure>

The code doesn't move the three lists. It sorts a list of positions, `order`, and reads each list through it.

### Why it is correct

Timestamps of one container never repeat, so each container has exactly one time order. The sort puts its updates in that order with nothing between them. So the pass makes every comparison the question asks for, and no others.

Two slips give wrong counts:

- **Skipping the sort by time.** In input order, container 7 in the last example goes 6, 1, 4. That looks like a fall and a rise. Over time it goes 1, 4, 6 and only rises.
- **Keeping the flags from the last container.** Container 3 ends with both flags true. If they are not reset, container 7 is counted too, and the answer is 2 instead of 1.

### Cost

Sorting `n` updates takes O(n log n) time. The pass after it visits each update once, which is O(n). So the total is O(n log n). The list of positions takes O(n) space.
