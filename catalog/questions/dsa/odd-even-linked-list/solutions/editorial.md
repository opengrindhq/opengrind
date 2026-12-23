## Find each node again from the head

The new order is easy to write down. Reaching its nodes is the hard part, because a node knows only the node after it.

The plainest plan counts the nodes and lists the indices in the new order. Indices count from 0, so the odd positions are 0, 2, 4 and the even ones 1, 3, 5. For each index, walk from `head` to that node and collect it. Once all are collected, link each to the next.

In the picture below, watch the grey nodes: every walk starts over.

<figure data-figure="rewalk"></figure>

The six walks follow 0 + 2 + 4 + 1 + 3 + 5 = 15 links. For n nodes that is about n² / 2, or 50 million for 10,000 nodes. So the time is O(n²), and the collected nodes take O(n) space.

## Collect the nodes, then relink

The walks repeat because a list can't jump to an index. An array can. Walk the list once, and store every node in `nodes`.

Now the new order is every second node from index 0, then every second node from index 1. Link each node in it to the one after.

<figure data-figure="pick"></figure>

The last node of the order must link to nothing. With an even count it already does. With an odd count it still has its old link: in 5, 6, 2 the new order ends on 6, which still points at 2. Leave that link, and the list goes round forever.

This is O(n) time, but the array costs O(n) extra space. The question asks for constant space.

## Two chains, joined at the end

Odd and even positions take turns. So the next node of the same group is always two links away: the node after the node after. We don't need an array to find it.

Keep one pointer on each group. `odd` starts on the first node and `even` on the second. Each pass writes two links:

1. `odd.next = even.next`: the odd chain skips the even node. Then `odd` moves on to the node it now links to.
2. `even.next = odd.next`: the even chain skips the odd node. Then `even` moves on too.

Each group grows into a chain of its own. At the end, one link joins them. Before the loop starts, save the first even node as `even_head`, because that last link needs it.

The picture below draws the list in two rows. Watch the grey zigzag turn into two straight chains.

<figure data-figure="chains"></figure>

### Why it is correct

No node is lost when its link in is overwritten, because `even` or `odd` is already on it. Each chain takes its nodes from front to back, so both keep their order. The one join puts the even chain after the odd one.

### When to stop

`even` is always ahead of `odd`, so it meets the end first. The loop runs while `even` is a node with a node after it.

- With an even count, `even` stops on the last node, which already links to nothing.
- With an odd count, the last pass links the last even node to nothing, and `even` becomes nothing. A test of `even.next` alone would crash here.

A list with no node or one node has no second node to start on, so it is returned as it is.

### Two traps

Forget the join, and the even nodes vanish. The picture below runs that on 7, 3, 6, 2, 1, the hidden test `trap-value-parity`.

<figure data-figure="dropped"></figure>

The other trap is to group by value. In the same test, the odd positions hold 7, 6 and 1. The answer is 7, 6, 1, 3, 2, so the 6 belongs in front, and the 3 doesn't.

### Cost

Each pass moves both pointers one node along their chains, so there are about n / 2 passes. That is O(n) time. Three pointers are all it keeps: O(1) extra space. This is a case of two pointers relinking a list in place.
