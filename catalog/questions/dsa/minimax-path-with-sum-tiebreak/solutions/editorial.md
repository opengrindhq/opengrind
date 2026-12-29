## Bottleneck first, then smallest total

A path here has two numbers, and they can pull apart. The path with the smallest total may cross one heavy edge. The path with the lightest edges may be long.

We could list every path and compare them. But the number of paths can double with every few nodes added, so that is far too slow for 100,000 nodes.

### Why one search is not enough

A tempting plan is one search that keeps the best pair for each node: the largest edge so far, then the total. The picture below runs it on the first example. Watch node 3.

<figure data-figure="one-pair"></figure>

Two ways reach node 3. One has largest edge 6 and total 8. The other has largest edge 4 and total 9. The plan keeps the second, because 4 is less than 6. Then both must cross an edge of weight 7, so both end with largest edge 7. The 4 gained nothing, and the smaller total was thrown away.

At node 3 we can't tell which pair is better, because we don't know how heavy an edge is still to come. So find that out first.

### First pass: the bottleneck

Call the smallest possible largest edge the **bottleneck**. To find it, ignore the totals. Start with no edges and add them one at a time, lightest first. Stop when the source and the destination are joined.

<figure data-figure="lightest-first"></figure>

The edge that joins them has weight 7. All the lighter edges together could not, so every path needs an edge of 7 or more. And now there is a path that needs no more than 7. So the bottleneck is exactly 7.

To see whether two nodes are joined, keep each joined piece as a group with one leader. Two nodes are joined when they have the same leader, and joining two groups means pointing one leader at the other. This is called union-find.

If the edges run out first, no path exists, so return an empty list.

### Second pass: the smallest total

Take out every edge heavier than 7. Any path that is left has a largest edge of at most 7, and none can do better than 7. So they all tie on the first number, and only the total matters.

That is a plain shortest path problem. Keep the smallest total found for each node. Always take the node with the smallest waiting total, and try its edges. No weight is negative, so nothing found later can reach that node for less. This is Dijkstra's algorithm, and a heap hands over the smallest waiting total.

<figure data-figure="smallest-total"></figure>

Watch node 3 again. It keeps the total 8 this time, and the answer is 7 and 15. When a node's total falls, its old entry stays in the heap. It is skipped when it comes out.

Each node also remembers which node its total came from. Following those links back from the destination gives the path in reverse.

### What breaks it

Build the second pass from all the edges, and keep those at or below the bottleneck. The first pass skips edges that join nothing new, such as 1 to 3 here, but the best path may need them. Using only the joining edges returns total 16 on `heavy-last-edge`.

A bottleneck of 0 is a real answer, since weights can be 0. Start it at -1, so that "not found" looks different. The test `two-nodes-zero` catches this.

### Cost

With `n` nodes and `m` edges, sorting takes O(m log m) time. The second pass puts at most `2m + 1` entries in the heap, and each costs O(log m). Setting up the lists for the nodes takes O(n). So the time is O(n + m log m). The groups, the neighbour lists and the heap take O(n + m) space.
