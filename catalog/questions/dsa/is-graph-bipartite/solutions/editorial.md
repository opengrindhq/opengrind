## Try every split of the nodes

Each link sets a rule: its two ends must be in different groups. The hard part is that no node says which group it wants. A choice for one node can break a link far away.

The simplest way is to guess. Each node goes in group 0 or group 1, so `n` nodes have 2^n splits. Take a split and check every link. If each link joins the two groups, the answer is `true`. If a link has both ends in one group, try the next split.

The picture below runs this on the first example. Watch for the red link: one is enough to rule a split out.

<figure data-figure="every-split"></figure>

It is correct, because no split is skipped. But every extra node doubles the number of splits, and 100 nodes have about 10^30. Each split may cost a pass over all `n` nodes and `m` links, so this is O(2^n × (n + m)) time. The split being tried takes O(n) space.

## Two colours, walking outward from each piece

Look at what a guess decides. Put node 0 in group 0. Every node linked to it must then be in group 1. Every node linked to those must be back in group 0. After the first node, there is nothing left to guess.

So give one node a group and let the links force the rest. Think of the group as a colour, 0 or 1. Keep a queue: the coloured nodes whose links are still to be checked. Take a node `u` from the front and look at each neighbour `v`:

- `v` has no colour: give it the other colour, and add it to the queue.
- `v` has the other colour: the link is fine.
- `v` has the same colour as `u`: no split works, so return `false`.

A queue visits nodes nearest first, so this is breadth-first search. Giving each node one of two colours this way is called two-colouring.

One walk colours only the nodes it can reach. When the queue runs empty, look for a node that still has no colour and start again there. The first node's colour is free in each piece, because no link joins two pieces.

The picture below runs this on the fourth example, a ring of four nodes and a second piece. Watch node 1, which can be reached through node 2 and through node 3. Both paths must agree on its group.

<figure data-figure="walk"></figure>

### When the paths disagree

The picture below runs `far-triangle`. Node 0 stands alone, and nodes 1, 2 and 3 are all linked to each other.

<figure data-figure="clash"></figure>

Node 1 forces both 2 and 3 into group 1, and then the link between them fails. The three links form an odd ring. Colours alternate along a path, so going round a ring of odd length brings you back needing the other colour.

### Why it's correct

If the walk ends without a clash, every link was checked and joins two colours. The colours are then a split that works.

If it finds a clash, no split works. Every colour in the piece was forced by its first node. Starting with the other colour swaps them all, and the two clashing nodes still match.

Two shortcuts break this. Walking from node 0 only returns `true` on `far-triangle`, because it never sees the ring. Splitting nodes into even and odd numbers fails on `numbering-trap`, where nodes 0 and 2 are linked.

### Cost

Each node joins the queue once, and each link is checked once from each end. That is O(n + m) time for `m` links. The colours and the queue hold at most `n` nodes each, so it is O(n) space.
