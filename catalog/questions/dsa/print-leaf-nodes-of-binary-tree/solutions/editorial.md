## Walk the tree level by level, then sort the leaves

The answer lists the leaves from left to right, but the list stores the tree from top to bottom. Two leaves that belong side by side in the answer can sit in far-apart branches.

So first find where each leaf sits. Go through the nodes in list order, with a queue of nodes still to handle. Each node takes the next two entries as its children. A left child gets the parent's column minus one, a right child gets the column plus one, and both get a depth one larger.

The picture below does this on `[1, 7, 3, -1, 9, 4, -1, -1, -1, 5, 6, -1, 2]`. Watch how a child's column and depth come from its parent.

<figure data-figure="walk"></figure>

### Putting the leaves in order

The plain way is to pick the leaves one at a time. For each place in the answer, look through every leaf not yet used and take the one that should come next. A list of 100,000 entries can hold 50,000 leaves, so that is over a billion checks.

But a leaf's place depends on three numbers only: its column, its depth and its value. So write them down as one record for each leaf, and sort the records once. Sorting 50,000 records takes under a million comparisons.

In the next picture, each step says why that leaf comes next.

<figure data-figure="sort-leaves"></figure>

### Why it is correct

The queue handles nodes in the order they appear in the list, so each node reads its own two entries. A missing child never joins the queue, so it takes none.

The rules start with the distance from the leftmost node, and the sort uses the column. Both give the same order, because the distance is the column minus one fixed number. After that, the sort compares depth and then value, just as the rules do. Two records that match on all three hold the same value, so their order makes no difference.

### Why every part of the record is needed

**Sorting by column only** leaves ties in the order the walk found them. On `[9, 4, 7, -1, 6, 1, 8]`, the leaves 6 and 1 share a column and a depth.

<figure data-figure="columns-only"></figure>

**Leaving out the depth** puts 2 ahead of 9 in the tree walked above. They share a column, and 2 is the smaller value, but 9 is two levels higher.

**Skipping the sort** returns the leaves in the order found. On `[5, 4, 6, 3]` that gives 6, 3. The leaf 3 is deeper, but it is further left, so the answer is 3, 6.

One more slip is to call a node a leaf when just one child is missing. In `[3, -1, 7]` the 3 has a right child, so only 7 is a leaf.

### Cost

With `n` entries, the walk handles each node once, which is O(n) time. The sort costs the most, so the total is O(n log n) time. The queue and the records take O(n) space. There is no recursion, so a very deep tree is safe.
