## Insert each node into a sorted list

A linked list has no index. You can't jump to a node or swap two far-apart places cheaply. You can only walk from the front and change links.

So start with the plainest plan. Keep a second list that is always sorted. Take the nodes one at a time, walk the sorted list to find where each belongs, and link it in there.

Two details keep the links safe. Save the node after the one you took, because linking overwrites its `next`. And start each walk from `dummy`, a spare node placed before the sorted list, so a new smallest node is no special case.

The picture below sorts five nodes. Watch the orange boxes: they are the nodes each walk passes.

<figure data-figure="insert"></figure>

This is correct, but a walk can cross every node already placed. If 50,000 nodes arrive already in order, that is over a billion steps. The time is O(n²). The space is O(1), because only links change.

## Split in the middle and merge

Putting one node into a sorted list can cost a whole walk. Joining two sorted lists also costs one walk, and it places every node. So get two sorted lists, and join them.

Where do they come from? Cut the list in half and sort each half the same way. This is merge sort.

### Cut the list in half

Walk with two pointers. `slow` moves one node at a time and `fast` moves two, so when `fast` runs out, `slow` is at the middle.

<figure data-figure="middle"></figure>

Then set `slow.next` to nothing. Without that cut, the first half would still run on into the second.

`fast` starts one node ahead for a reason. With two nodes, `slow` then stays on the first, and each half gets one. If both started on the first node, `slow` would end on the second. The first half would still hold both nodes, and the calls would never end. The test `two-nodes` catches it.

### Halve, then merge back up

Keep cutting until a list has one node, or none. That is already sorted, so nothing is left to do but merge.

The picture below draws all the cuts at once, then runs the merges in the code's order. The code finishes the first half completely before it cuts the second.

<figure data-figure="pieces"></figure>

### Merge two sorted halves

Both halves are sorted, so the smallest value left is always at one of the two fronts. Link the smaller front after the merged list, and move on in the half it came from. When one half runs out, a single link attaches the rest of the other.

The picture below shows all four merges, one step for each comparison. The last row is the answer.

<figure data-figure="merge"></figure>

### Why it is correct

A list of one node is sorted. Each merge turns two sorted lists into one, and every node of both ends up in it. So every list on the way up is sorted, including the whole one.

The trap is two equal fronts. Link one and leave the other at its front: it is linked later. Treating the pair as one node loses a value. On `[2, 1, 2, 1, 0]`, the test `duplicates-mixed`, that mistake returns fewer than five nodes.

### Cost

On each level of the tree, a node is cut away once and linked once at most. So a level costs one pass over the list, or O(n). Halving 50,000 nodes down to one takes about 16 levels, which is log n. The time is O(n log n).

No node is copied. The only extra space is the calls waiting on each other, one for each level: O(log n).
