## Check whether a vertex was seen by searching the list

An edge can lead to a vertex we already have. So the hard part is knowing, for every entry, whether that vertex is new.

The simplest way is to keep one list, `order`, of the vertices reached so far. It starts with 0. Handle its vertices from left to right: to handle a vertex, read its neighbours in the order listed. For each neighbour, search the whole of `order`. If it is not there, add it to the end.

The picture below runs this on the first example. Watch how many boxes each search reads.

<figure data-figure="search"></figure>

The answer is right, but each search can read the whole list. Suppose vertex 0 points at all 99,999 others, as in the test `long-star`. The list grows to 100,000, so the searches read about 5 billion items. The time is O(n × m), where `m` is the number of entries in all the lists. The space is O(n).

## The output list doubles as the line

The search answers a yes-or-no question: was this vertex reached before? One mark for each vertex answers it in a single look. That takes the cost of an entry from a whole search down to one step.

The rest stays the same. The part of `order` we have not handled yet is a waiting line. The index `i` says where that part begins. Nothing is removed from the front, so nothing has to move.

The picture below runs it on the same graph. Watch where 3 joins, and which vertex is handled before it.

<figure data-figure="walk"></figure>

A waiting line that serves the earliest arrival first is called a queue. This walk is breadth-first search, or BFS.

### Why the order is right

The task asks for two things: handle vertices in the order they are first reached, and list them in that order. One list does both. A vertex joins the end when it is first reached, and the index handles the list from the left.

It also gives one distance at a time. Handling a vertex only adds vertices one edge farther away, and they go behind everyone already waiting. So all vertices at one distance are handled before any at the next.

A vertex that no path from 0 leads to never joins, so it never appears. If the list of 0 is empty, the answer is `[0]`.

### Repeated entries

A list may name a vertex twice, or name its own vertex. The picture below runs the third example, which does both. Watch the mark that each entry looks at.

<figure data-figure="marks"></figure>

### Two near misses

The first is a stack, which takes the vertex added last. The picture below runs it on the test `two-children-order`. The neighbours of 0 come out in the reverse of their listed order.

<figure data-figure="stack"></figure>

Adding each list backwards would not save it. The stack would still follow one path onward before it finished the nearer vertices.

The second is marking a vertex when it is handled, instead of when it joins. The picture below runs that on the test `shared-neighbour`.

<figure data-figure="late"></figure>

Between joining and being handled, a vertex can be reached again. Marking it as it joins closes that gap.

### Cost

Each vertex joins the list once, and each entry is read once. The time is O(n + m). The marks and the list take O(n) space.
