## Add up every downward path again

A path can start at any node and end at any node below it. So we don't know where to begin adding, or where to stop.

The simplest way is to try them all. Pick the node where the path ends. The path can start there, or at any node above it. Climb from the end node to each of those starts, add the values on the way, and count the sums that equal the target.

The picture below does this on the first example, one end node at a time.

<figure data-figure="every-path"></figure>

Every downward path has one start and one end, so each is checked exactly once. We never stop early. Values can be negative, so a sum that is too big can still come back down.

### Cost

For an end node at depth `d`, we add up `d` paths of up to `d` values each. That is O(n · depth²) time. A chain of 1,000 nodes needs over 160 million additions, nearly all of them repeats. The parent links take O(n) space.

## Running totals with a count of each

We can get a path's sum without adding up the path. Keep a running total: every value from the root down to a node. The picture below takes one path from the example.

<figure data-figure="difference"></figure>

So a path's sum is the total at its end, minus the total just above its start.

Now stand on a node with running total `total`. A path that ends here matches if the total above its start is `total - target_sum`. We call that number `need`. We don't have to climb to look for it. A map can tell us how many times each total occurs above us, so one look counts every matching path that ends here.

The map starts with total 0 counted once. That is the total above the root, and it stands for paths that start at the root.

Walk the tree depth first, going all the way down one branch before the next. In the picture below, each column of the map holds a node, its running total and that total's count. Watch what happens to a total when the walk leaves its node, and then what 6 looks up.

<figure data-figure="walk"></figure>

This is the prefix sum idea from arrays, used on a tree.

### Why totals must come off the map

Every start must be above the end, on the same branch. The map must therefore hold only the totals above the current node. When the walk leaves a node, nothing still to come is below it, so we take its total off.

The picture below skips that line.

<figure data-figure="stale-total"></figure>

The test `stale-sibling` catches the same mistake on three nodes.

### Two more traps

- Without the starting 0, every path from the root is missed. The test `root-match` returns 1 in place of 2.
- Look up `need` before adding the node's own total. With a target of 0, `need` equals `total`, so the node would match itself with an empty path. The test `zero-tree` catches this.

That test also shows why we keep counts. With zeros or negative values, the same total can occur several times above a node, and each one is a different path.

### Cost

Each node is entered once and left once, with constant work on average each time. So this is O(n) time.

The walk itself needs O(depth) space. The map keeps an entry even after its count drops to 0, so it can grow to one entry per node: O(n) space. Deleting an entry when its count reaches 0 brings the total down to O(depth).
