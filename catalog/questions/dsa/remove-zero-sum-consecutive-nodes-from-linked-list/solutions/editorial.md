## Rescan until nothing changes

A run that adds up to zero can start at any node and have any length. And deleting one run can bring two nodes together that cancel each other.

The simplest way is to try every start. From each node, add up the values after it. If the total reaches 0, link the node past everything just added. That cuts the run out.

A run can start at the head, which has no node before it. So put an extra node in front, called a dummy node, and start there.

After a cut the list has changed, so go back to the dummy and scan again. Stop when a whole scan cuts nothing. In the picture below, watch how often the same values are added up again.

<figure data-figure="rescan"></figure>

It is correct: only zero runs are cut, and the last scan proves none is left. But one scan can try about `n` starts and add up to `n` values from each. There can be about `n` cuts, each followed by a new scan. That is O(n³) time and O(1) space.

## Running sums, keeping the last node for each sum

Use one running total from the front, instead of a new total from every node. Say the total is 3 at one node, and 3 again at a later node. Then the values added in between changed nothing: they add up to 0.

So two places with the same total mark the two ends of a zero run. This is the prefix sum idea: a prefix sum is the total of everything from the start up to a node.

The first walk finds those places. It keeps a hash map, a table that finds a value by its key. The key is a total, and the value is the last node that has it. When a total comes back, the later node replaces the earlier one.

<figure data-figure="totals"></figure>

The second walk does the cutting. It builds the total again from the dummy. At each node it looks up the last node with the same total, and links to whatever comes after that one.

<figure data-figure="jump"></figure>

If a node is itself the last with its total, its link does not change.

### Why the last node

The last node gives the longest cut. Any shorter run inside the stretch goes with it, so nested runs need no extra work. The fourth example has one.

<figure data-figure="nested"></figure>

Keeping the first node instead breaks the list. A later node with the same total would link back to an earlier one, and the walk would never end. The first example already shows it.

### Why no run is left

The skipped values add up to 0, so the total at the next node is the same as in the first walk. The table is still right for it.

Each node we keep links past the last node with its total. So no two nodes that stay, the dummy included, share a total. A zero run would need two that do.

### Why not cut during the first walk

It is tempting to cut as soon as a total comes back. But the nodes just cut have left their totals in the table. A later node can find one of them and change the link of a node that is no longer in the list.

<figure data-figure="old-totals"></figure>

One walk can work, but it must also remove the totals of every node it cuts. Two walks avoid that.

### Cost

Each walk visits a node at most once and does one table step there. That is O(n) time on average. The table holds at most one entry per node plus the dummy, so it takes O(n) space.
