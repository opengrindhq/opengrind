## Search the tree for each parent

If someone gave us the labels along the path, this would be easy: count the places where two neighbours differ. But nobody gives us the path. It may have to go up, and a node links only down, to its children.

The root can reach every node by going down. So to climb one step, search the tree from the root for the node above. Note the label of the edge between them, then do the same from there, up to the root.

The pictures below use the fourth example, from 7 to 8. Watch how every search starts at the root again and reads nodes that were read before.

<figure data-figure="search-again"></figure>

Now we have two climbs to the root, but the path may not go that high. Read both rows from the root's end. While the labels are equal, both climbs use the same edges, so the path doesn't need them. Drop them. What is left is the way up and the way down.

<figure data-figure="drop-shared"></figure>

Then walk along the joined labels and count the neighbours that differ. In `L L R L` two pairs differ, at 4 and at 6, so the answer is 2.

### Cost

One search can read all n nodes, and we do one for every level above the two nodes. That is O(n × d) time, where d is the depth of the deeper one. On a chain of 100,000 nodes it is billions of reads. Each search keeps a list of the nodes it has reached, and that takes O(n) space.

## Climb to the shared ancestor

Every search asks the same thing: who is above this node? Visit the tree once, and we can write down all the answers. For each child, keep its parent and the label of the edge between them.

<figure data-figure="parents"></figure>

Now one step up takes one look. Climb from the source to the root and mark every node on the way, the source included. Then climb from the destination, noting labels. **The first marked node we reach is the top of the path.** It is called the lowest common ancestor: the lowest node that is above both ends, where a node counts as above itself.

Watch the second climb stop at 4, two levels below the root.

<figure data-figure="two-climbs"></figure>

The path is one row of labels now, so compare each label with the one before it.

<figure data-figure="compare-pairs"></figure>

### Why it's correct

Two nodes of a tree have only one path between them. It climbs to the lowest common ancestor and goes down from there, so our row holds every edge of it, in order. A turn is a node between two edges with different labels. Each such node is one pair of neighbours in the row.

If one end is above the other, one side of the path is empty. If both ends are the same node, the row is empty and the answer is 0.

### The turn at the top

It is tempting to count the turns on each side and add them. The picture below shows what that misses.

<figure data-figure="halves"></figure>

On `siblings-trap`, each side has a single edge, so this version finds nothing to compare and returns 0. The answer is 1.

Two more slips give wrong counts on `example-2`:

- **Not reversing the destination's labels.** We note them from the bottom up, but the path goes down there. Two `R`s then meet at the top node, so its turn is lost, and the count is 1, not 2.
- **Labelling an edge by the way you walk it.** Going up from a left child looks like a step to the right, but the edge is still `L`.

### Cost

One visit to each node writes down the records. Each climb and the count take at most one step for each node. That is O(n) time, and the records take O(n) space.

Everything is a loop, so a very deep tree can't overflow the call stack.
