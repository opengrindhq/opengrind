## Reuse the zero nodes

Adding up one group is easy. The question is where to put its sum, and how to be rid of every other node.

The simplest answer is a new list. Walk the nodes with a running total, and at each zero after the first, add a new node holding the total. That takes one pass, but it needs a new node for every group. With 200,000 nodes, that can be about 100,000 groups.

We don't need the new nodes. Look at where the zeros stand in the last example, `head = [0, 4, 2, 0, 3, 0]`:

<figure data-figure="opening-zeros"></figure>

**The zero just before a group is a spare node, already in the right place for that group's sum.** The zeros that open groups are also in the right order. So we write the sums into them and link them together.

Three variables are enough:

- `opener` is the zero that started the group being summed.
- `total` is the sum of that group so far.
- `cur` is the node being read.

When `cur` is on a number, add it to `total`. When `cur` is on a zero, the group has just ended. Write `total` into `opener`, link `opener` to `cur`, and move `opener` there. Then set `total` back to 0.

The picture below walks the same list. Watch the lower list, which is read from the head after each step. It gets shorter each time a group closes.

<figure data-figure="walk"></figure>

The last zero needs one check. It closes a group but opens none. So when `cur` has no next node, link `opener` to nothing instead of to `cur`. The head never changes, because the first zero opens the first group.

### Why it's correct

Every number lies between one opening zero and the next zero. `total` is 0 at the start of a group and changes only at that group's numbers. So what we write is exactly that group's sum.

Changing the list as we walk it is safe. We only write to `opener`, which is always behind `cur`. The nodes still to be read keep their values and links.

### The total that never restarts

The easy slip is leaving out the restart. The first sum is still right, so a list with one group doesn't show it. The picture below runs that mistake on `head = [0, 3, 0, 4, 0]`. Watch where the brace starts.

<figure data-figure="never-restarted"></figure>

It gives 3 and 7, but the answer is 3 and 4.

### Cost

`cur` visits each node once and does constant work there. For `n` nodes that is O(n) time. We keep two links to nodes and one number, and make no new nodes, so it is O(1) extra space.
