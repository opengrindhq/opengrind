## Work up from the leaves

Every leaf must lose its path to the root, but the cut doesn't have to sit just above the leaf. One cut higher up removes many leaves at once, and it may cost more or less than they do.

The simplest way is to try every set of cuts and keep the cheapest one that works. A tree of n nodes has n − 1 edges, and each is cut or kept, so there are 2ⁿ⁻¹ sets. With 30 nodes that is already over 500 million.

### One child, one choice

Most of those sets repeat the same small decision. Take one child of a node. There are only two ways to deal with its leaves:

- **Cut its edge.** You pay the child's value, and everything under it goes too.
- **Keep its edge.** You then have to clear every leaf below the child, at the cheapest cost.

Pay the smaller of the two. The children of a node sit in separate parts of the tree, so a cut under one never helps another. Their prices simply add up.

A leaf is the exception. If its edge stays, the leaf stays connected, and no cut below it can change that. So keeping it costs infinity, and its edge is always cut.

### Children first

The price of a child needs the cost below it, so children must be settled before their parent. First list the nodes so that every parent comes before its children. The picture below does this with a pile (a stack). Watch the blue children: they always land later in the list than their parent.

<figure data-figure="list-nodes"></figure>

Now read that list backwards. Each node's cost starts at 0, and each of its children adds its price. In the picture below, every step prices one child. Watch the orange pair of cells: a total finished higher up in the table comes back as the "clear below it" cost of that same node.

<figure data-figure="price-children"></figure>

Both choices win somewhere. One cut above the 4 beats clearing its leaves for 8. The 10 goes the other way, because clearing below it costs only 6. This is dynamic programming on a tree: each node stores one number, and its parent reuses it.

### Why it's correct

Below any child, the edge is either cut or kept, and we price both at their cheapest. The two parts of the tree under a node can't affect each other, so adding their cheapest prices gives the cheapest total. The root has no edge to cut, so its total is the answer.

The easy mistake is to treat a leaf like any other child. The cost below a leaf is 0, so the smaller of the two is always 0. The picture below shows that version on a root with two leaves.

<figure data-figure="free-leaves"></figure>

Taking the cheapest child instead of adding them all fails too. With leaves 4 and 6 under the root it returns 4, and the 6 is still connected. The answer is 10.

### Cost

Each node is listed once and priced once, so this takes O(n) time. The list, the pile and the stored costs hold at most n entries each, so it takes O(n) space. A recursive version does the same work, but a chain of 100,000 nodes can overflow the call stack. The list avoids that.
