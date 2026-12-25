## Walk the list once, remembering two positions

Turning points can sit anywhere in the list, and any two of them could be the closest pair or the farthest pair. In a list that goes up and down at every node, almost every node is one.

The simplest way is to write down the position of every turning point, then compare every pair. It is correct, but 100,000 nodes can give about 5 billion pairs. That is O(n²) time, plus O(n) space for the positions. Most of those comparisons can't win.

### Finding the turning points

One node needs only two others: the node before it and the node after it. So walk with three names, `prev`, `cur` and `nxt`, and test `cur` at each step. Start `cur` on the second node, and stop when it reaches the tail. The head and the tail have only one neighbour each, so they are never tested.

The picture below walks the third example. Watch the two equal nodes: each ties with the other, so neither counts.

<figure data-figure="spot"></figure>

### Measuring without comparing every pair

Positions only grow as we walk. So when we reach a turning point, the nearest one behind it is the last one we met. The farthest one behind it is the first one in the list. Any other turning point lies between those two, so it is neither the nearest nor the farthest.

That means two remembered positions are enough: `first` and `last`. For each new turning point at `index`:

- `index - last` may be a new smallest distance, so keep the smaller of the two.
- `index - first` is always the new largest distance, because `index` has grown and `first` has not moved.

Then this turning point becomes `last`. The picture below runs this on the same list. Watch the two braces: one reaches back to the nearest, the other to the first.

<figure data-figure="measure"></figure>

Here the largest distance is 5, but no two turning points in a row are more than 3 apart. Keeping the widest gap between neighbouring turning points would return 3, so the largest must be measured from `first`.

### Why nothing is missed

Every pair has a later turning point. When the walk reaches it, we measure it against its nearest and its farthest partner behind it. Every other partner gives a distance between those two. So no skipped pair can be smaller than the smallest, or larger than the largest.

If the walk finds no turning point, or only one, there is no pair. Then the answer is `[-1, -1]`.

### The slip to avoid

The test must be strict. The picture below runs a version that uses "at least" and "at most" on `[2, 3, 3, 3, 2]`. It counts all three equal nodes.

<figure data-figure="tie-trap"></figure>

### Cost

Each node is tested once, with a few comparisons, so this takes O(n) time. We keep three nodes and a handful of numbers, however long the list is, so it takes O(1) space.
