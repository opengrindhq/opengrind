A node's value says nothing about its depth. Depth comes from where the node hangs, and the list only shows that indirectly: a missing child takes no slots, so it shifts everything after it.

## Climb from every node to the root

A depth is the number of lines between a node and the root. So we can stand on a node, climb to the root and count.

To climb, we need each node's parent. The pairs of slots follow the nodes in list order. So slots 1 and 2 belong to node number 0, slots 3 and 4 to node number 1, and slot `s` to node number `(s - 1) / 2`, rounded down. Only real nodes are numbered. We collect their positions in a list first, and look the parent up there.

The picture climbs from each node in turn. Watch the orange part: it is a climb we have already made.

<figure data-figure="climbs"></figure>

These seven nodes cost 0 + 1 + 1 + 2 + 2 + 3 + 3 = 12 lines. That is fine for a bushy tree. In a single chain of 100,000 nodes, the climbs add up to about 5 billion lines, which is far too slow.

**Cost.** Time is O(n × h), where h is the height of the tree, and O(n²) for a chain. The list of nodes and the longest path take O(n) space.

## Walk the slots with a queue

Every climb lands on the parent first, and the rest is the parent's own climb. So once the parent's depth is known, there is nothing left to count: **a child's depth is its parent's depth plus one.**

The list already names every parent before its children. We need one pass that takes the nodes in that order and hands each depth down.

A queue does this. It is a line of waiting nodes: we take from the front and add at the back. Each step takes one node, writes its depth, and reads the next two unused slots as its children. A real child joins the back of the queue with a depth one larger. A `-1` is skipped.

Watch the bracket under the list. It moves two slots along at every step, and it is always over the children of the green node.

<figure data-figure="hand-down"></figure>

This order, one level after another, is called breadth-first search.

### Why it is correct

Slots are read from left to right, so nodes join the queue in list order. They leave in the same order. The pairs of slots follow that order too, so the next unused pair always belongs to the node just taken.

Taking the newest node instead breaks this. On the same seven-node list, the node holding 2 would be taken before the node holding 8 and would get slots 3 and 4, which belong to 8. The node holding 4 then gets depth 3, but it is 2 lines below the root.

### The shortcut that fails

In a full tree, a slot's number is enough to know its depth. It is tempting to use that and skip the walk. The picture tries it on a chain.

<figure data-figure="slot-number"></figure>

One missing child can move every later pair of slots earlier. The depth has to come from the parent, never from the slot number.

### Cost

Each node joins the queue once and leaves once, and each slot is read once. That is O(n) time. The new list holds 2n + 1 entries, and the queue holds at most n nodes, so the space is O(n).
