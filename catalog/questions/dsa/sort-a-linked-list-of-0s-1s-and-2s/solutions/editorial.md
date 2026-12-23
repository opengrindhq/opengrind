## Insert each node into a sorted chain

Values can't be changed here, so it is not enough to count the 0s, 1s and 2s and write them back. The nodes themselves must move, and a node is reached only through a link.

The plainest plan grows a second chain that is always sorted. Take the nodes one at a time. For each, walk the chain while the next value is not larger, then link the node in there. A node smaller than the chain's first goes in front.

In the picture below, watch the grey nodes in the chain: each step looks at them to find the place.

<figure data-figure="insertion"></figure>

It is correct, because the chain is sorted after every step. But a node that belongs at the end walks past every node placed before it. In a list of 100,000 equal values, every node does that, which is about 5 billion links followed. So the time is O(n²). The space is O(1), since only links change.

## Collect three chains and join them

The walk looks for the end of a group of equal values. There are only three such groups, so we can remember where each one ends.

Keep three chains, one for each value. Each has a `head`, its first node, and a `tail`, its last. Read the list once. Cut each node off, and link it after the tail of its own chain. The picture below does this for the first example. No step walks a chain.

<figure data-figure="collect"></figure>

Now each chain holds equal values, so each is already sorted. Join them in order. `out_tail` is the last node joined so far, and one link from it to the next chain's head brings in that whole chain.

<figure data-figure="join"></figure>

### When a value is missing

Some chains may be empty. The next picture runs the join on the second example, 2, 2, 0, which has no 1s.

<figure data-figure="skip"></figure>

An empty chain is skipped, and `out_tail` stays where it was. If the chain of 0s is empty, the answer starts at the first chain that has nodes. If all three are empty, so was the list, and the answer is empty too.

### Why it is correct

Every node goes into exactly one chain, the one for its value. The join takes every chain that has nodes, with the 0s before the 1s and the 1s before the 2s. So no node is lost, and none is out of order.

### Two traps

**An old link left in place.** In the first example, the 2 first links to the second 1. The answer ends on that 2. If its old link stays, the last 1 leads to the 2 and the 2 leads back to that 1, forever. That is why each node's link is cleared when it is cut off. Save the next node first, or the rest of the list is lost.

**Forgetting the 1s.** Putting the 0s in front and the 2s at the end does not place the 1s. On the hidden test `ones-then-zero`, the list 1, 0, joining only the outer chains returns 0 and drops the 1.

### Cost

Each node is moved once, with a fixed amount of work, and the join looks at three chains. That is O(n) time. Three heads, three tails and a few other pointers are all it keeps, so the extra space is O(1). Splitting the nodes into three groups this way is a three-way partition.
