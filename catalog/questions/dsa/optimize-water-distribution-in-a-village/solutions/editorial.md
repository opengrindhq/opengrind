## Scan every line for each join

One house can't decide alone. Whether a pipe helps depends on whether the house at its other end has water.

The picture below shows a rule that ignores this. Each house pays for its own well or its cheapest pipe, whichever costs less. Watch houses 2 and 3.

<figure data-figure="each-alone"></figure>

Both pay for the pipe between them, and neither digs. A pipe only passes water on. The water itself comes from a well.

### Make a well a line

The hard part is having two kinds of choice. **So add one imaginary box, the source, and draw each well as a line from the source to its house.** The line costs what the well costs. Now a well and a pipe are the same kind of thing.

<figure data-figure="source"></figure>

A house has water when chosen lines link it to the source. So we need the cheapest lines that link all `n + 1` boxes. That is a minimum spanning tree.

### Join groups, cheapest first

Think in groups. A group is a set of boxes linked by the lines chosen so far. At the start every box is alone, and a line is useful only if it joins two groups.

The simplest method scans every well and pipe for the cheapest line that joins two groups. It chooses that line, merges the groups, and scans again. After `n` joins, all the boxes are one group.

In the picture below, each box has a label that names its group. The first line chosen is a pipe between two dry houses. That is fine: one later line will bring water to both.

<figure data-figure="scan"></figure>

It is correct, for a reason we prove in the next part. But with `p` pipes, each of the `n` joins reads all `n + p` lines again. That is O(n × (n + p)) time, or 200 million reads for 10,000 houses and 10,000 pipes. The lines and labels take O(n + p) space.

## Sort the lines, then join groups

Once a line lies inside a group, it stays inside, because groups only grow. So no line needs a second look. **Sort wells and pipes together by cost and walk them once: choose each line that joins two groups, and skip the rest.** This is Kruskal's algorithm.

### Why the cheapest join is safe

Could the cheapest join cost us more later? Take a full plan that keeps the lines chosen so far but skips this one.

<figure data-figure="swap"></figure>

The swap links every house and never costs more. So some cheapest plan always contains the line we choose. That holds at every step, so the finished set is a cheapest plan too.

### Telling groups apart quickly

For each line we ask whether its two ends are in the same group. Each box points at a parent in its group. A box that is its own parent is a root, and it names the group.

- **Two different roots:** choose the line, and point one root at the other.
- **The same root:** skip the line.

This structure is called union-find. The picture below runs the whole walk. Watch the well at house 2: it is cheaper than the well at house 4, but it is skipped.

<figure data-figure="cheapest-first"></figure>

There is always an answer, because every house has a line to the source. The code reads the list to its end. It could also stop after `n` lines are chosen.

One near miss leaves the source out. It joins the houses with the cheapest pipes, then adds the cheapest well once. On `trap-single-well`, no pipe reaches house 3, so one well can't serve everyone. That code returns 5, and the answer is 10.

### Cost

Sorting `n + p` lines takes O((n + p) log(n + p)) time. Each line then costs two walks up to a root. On the way, the code points each box it passes at its grandparent, which keeps later walks short. So the sort sets the total. The lines and the parents take O(n + p) space.
