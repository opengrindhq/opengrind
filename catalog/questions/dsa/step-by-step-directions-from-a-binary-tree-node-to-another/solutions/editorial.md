## Search the whole tree for each parent

The walk may have to go up, but a node links only down, to its children. Standing on the start, we can't even see its parent.

The root can reach every node by going down. So find two paths: from the root to the start, and from the root to the destination. We build each one backwards. Search the tree for the node's parent, then for that node's parent, until we reach the root.

The pictures below use the fourth example, from 1 to 2. Watch how every search starts at the root again, and reads nodes that were read before.

<figure data-figure="search-again"></figure>

Now we have two strings of `L` and `R`. If they begin with the same moves, both paths go through the same nodes at first. The walk doesn't need that part, so drop it from both. Turn every move left in the start's path into a `U`, then add what is left of the destination's path.

<figure data-figure="drop-shared"></figure>

### Cost

One search can read all n nodes, and we do one for every level above the two nodes. That is O(n × d) time, where d is the depth of the deeper one. On a chain of 100,000 nodes it is billions of reads. The nodes still to search and the two paths take O(h) space, where h is the height of the tree.

## Record each parent, then climb to the meeting point

Every search answers the same kind of question: who is the parent of this node? Visit the tree once, and we can write down all the answers. For each child, keep its parent and the side it hangs on.

<figure data-figure="parents"></figure>

Now climbing one step takes one look. First climb from the start to the root, and collect every value on the way, the start included. Then climb from the destination, and note the side at each step. **The first collected node we reach is where the walk turns.** This node is called the lowest common ancestor: the lowest node that is above both, where a node counts as above itself.

Watch the second climb below. It stops at 3, before it gets to the root.

<figure data-figure="two-climbs"></figure>

The walk is one `U` for each step from the start up to that node, then the noted sides in reverse.

### Why it's the shortest

A tree has only one route between two nodes that never repeats a node. It climbs from the start to the lowest common ancestor, then goes down. Any other walk goes somewhere and comes back, which only adds moves.

If one node is above the other, half of the walk is empty. When the start is above, there is no `U`. When the destination is above, there are only `U`s.

### Two easy mistakes

- **Always climbing to the root.** On `siblings-under-one-parent`, the answer is `UR`. A walk through the root gives `UULR`, two moves too many.
- **Forgetting to reverse the sides.** We note them from the destination up, but the walk goes down. On `two-letter-descent`, the answer is `RRL`, and the sides as noted read `LRR`.

### Cost

One visit to each node writes down the parents, and each climb takes at most n - 1 steps. That is O(n) time. The parent records, the queue and the collected values take O(n) space.

Both the visit and the climbs are loops, so a very deep tree can't overflow the call stack.
