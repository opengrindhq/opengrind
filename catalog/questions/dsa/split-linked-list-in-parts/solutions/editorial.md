## Recount before every cut

Cutting a list is easy. Knowing where to cut is hard, because a linked list doesn't say how long it is.

So count. Before each part, walk over the nodes still left and count them. Share that number over the parts still to make, and round up. Take that many nodes, cut the link after them, and do the same for the next part.

The picture below makes four parts out of six nodes this way. Each tinted square is one node counted. Watch how often the last nodes are counted.

<figure data-figure="recount"></figure>

The sizes are right. Rounding up makes a part take a spare node as early as it can, so longer parts come first.

But the counting repeats. Here 13 squares are tinted for six nodes. With 1,000 nodes and 50 parts, the counts visit 25,500 nodes. That is O(k × n) time in the worst case, and O(k) space for the parts returned.

## One count, then one cut

The first count already told us everything. The sizes depend only on `length` and `k`, so we can work them all out before the first cut.

Divide `length` by `k`. The rounded-down result is the even share, `base`, and every part gets it. The remainder, `extra`, is the number of nodes left over. It is always smaller than `k`, so the first `extra` parts take one more node each and none is left.

Then walk the list a second time. For each part, stop on its last node, save the node after it, and cut the link between them. The saved node starts the next part.

The picture below does this on the same six nodes. Under the list, each column is one part. Watch the squares fill in before any link is cut.

<figure data-figure="cut"></figure>

### Why it is correct

Every size is `base` or `base + 1`, so no two parts differ by more than one. The larger size goes to the first parts, so a longer part never comes after a shorter one. The sizes add up to `length`, so each node lands in exactly one part.

### Two ways to get the sizes wrong

**Rounding every share up.** Ten nodes in four parts would be cut as 3, 3, 3 and 1. The last part is two shorter than the others. The right sizes are 3, 3, 2 and 2.

**Giving the spare nodes to the last part.** Seven nodes in four parts would be cut as 1, 1, 1 and 4. The right sizes are 2, 2, 2 and 1.

### More parts than nodes

When `k` is larger than `length`, the even share is 0. The first `length` parts take one node each, and the rest are empty. The code needs no special plan for this, but it must still add the empty parts.

The picture below makes four parts out of three nodes. Watch the last step: nothing is taken, and yet a part is added.

<figure data-figure="short-list"></figure>

### Cost

One walk counts the nodes and one walk cuts them. The loop also runs once for each part, even an empty one. That is O(n + k) time.

The nodes are reused, so the only new memory is the list of `k` parts: O(k) space. The original list is gone afterwards, because its links were cut.
