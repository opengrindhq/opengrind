## Link each depth as a list

A node can reach its children, but it can't reach the node beside it. Two neighbours may even have different parents. So we need some way to see a whole depth in order.

The simplest way is to write each depth down. Keep a list of the nodes on one depth, from left to right. Link each node to the one after it in the list. Then replace the list with their children, taken in the same order. This is a breadth-first search, a walk that finishes one depth before starting the next.

The picture below runs this on the third example. Watch the orange list grow as the walk goes down.

<figure data-figure="level-lists"></figure>

Every node joins the list once, so this takes O(n) time. The list is the problem. The bottom depth of a perfect tree holds just over half of all the nodes, 8 of the 15 here. They are all in the list at once, so the extra space is O(n).

## Walk each depth through its next pointers

Once a depth is linked, its `next` pointers are the list. We can walk along them from left to right, so we don't have to store the nodes anywhere else.

So stand on a linked depth, and link the one below it. Each node we visit sets up to two links:

- **Its own two children.** The left child links to the right child.
- **The pair between two parents.** The right child links to the left child of the node on our right. We reach that node through our own `next`.

The top depth is one node, so it starts out linked. Walk it, go down to the first node of the next depth, and walk that.

In the picture below, blue arrows join two children of one parent, and orange arrows join two parents' children. Watch the third depth: the walk gets from 1 to 12 only over an orange link it set earlier.

<figure data-figure="walk-links"></figure>

### Why nothing is missed

Take any two neighbours on one depth. Either they share a parent, or they are the right child of one parent and the left child of the next. The tree is perfect, so no child is missing and there is no third case. Each visit sets both kinds.

Every link the walk follows is ready in time, because a whole depth is linked before we step down to it.

### The trap

It is easy to link the two children and forget the pair between parents. The picture below runs that mistake on the same tree.

<figure data-figure="siblings-only"></figure>

The missing link does more than leave a gap. It cuts the walk short, so half of the bottom depth gets no links. The test `cross-parent` catches this on a smaller tree, where 6 should link to 10.

A second slip is to link the right child to the next parent itself. That link points one depth too high. It must go to that parent's left child.

### Cost

The walk visits each node above the bottom depth once, with constant work each time, so it takes O(n) time. It keeps only two variables, `leftmost` and `node`. The links it follows are part of the answer, so the extra space is O(1).
