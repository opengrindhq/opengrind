## Scan every room for every query

Each query cares about two things at once. The room must be big enough, and its id must be close. Sorting the rooms by id helps with one, and sorting by size helps with the other.

The simplest way needs no sorting. For each query, look at every room. Skip the ones that are too small, and keep the closest of the rest.

The picture below draws each room as a dot, with its id across and its size up. A query is then a height to clear and a line to stand near.

<figure data-figure="every-room"></figure>

It is correct, because no room is skipped. But 100,000 rooms and 10,000 queries make a billion looks. The time is O(n × q), and the extra space is O(1). Look at the crosses, too: the same small rooms are turned down again and again.

## Remove rooms in order of minimum size, find neighbours with skip pointers

Start with one query. Suppose the rooms that are too small are already gone. Going left from the preferred id, the first room we meet beats every room behind it, because those are further away. The same holds going right. So only two rooms can win.

<figure data-figure="either-side"></figure>

But "too small" changes from query to query. So we choose the order: answer the queries from the smallest minimum size to the largest. A room too small for one query is then too small for every query after it. It can be removed once and never looked at again.

The picture below runs this. Watch the shade rise, and the crosses stay.

<figure data-figure="rising-line"></figure>

Each answer goes back to the place its query had in the input.

### Jump over the removed rooms

One thing is left: finding the nearest room that is still there. Put the rooms in id order. A binary search finds the gap between two rooms where the preferred id falls. The rooms right beside that gap may be gone, and walking past them one at a time could take thousands of steps.

So give each gap two links, one for looking right and one for looking left. At first each link holds its own gap's number, which means "stop here". Removing a room changes two links: the gap before it now leads right to the gap after it, and the gap after it leads left to the gap before it.

To look right, follow the right links until one points at itself. On the way, point each gap we visit two links ahead, so that later walks are shorter. This is union-find with path compression: gaps with only removed rooms between them form one group.

<figure data-figure="links"></figure>

### Why nothing is missed

A room is removed only when it is too small for the current query, so it is too small for all later ones. A link only ever jumps over removed rooms. So each walk ends at the nearest room that is big enough on that side, or at the end of the row.

On a tie, take the left room, since it has the smaller id. In the `tie-lower-id` test, rooms 3 and 9 are both 3 away from 6, and the answer is 3.

The order matters. If the queries ran as given, a large minimum size would remove rooms that a later, smaller one still needs. On the second example, that returns -1 for the second query instead of 10.

### Cost

Sorting the rooms and the queries takes O(n log n + q log q) time. Each room is removed once, with constant work. Each query does one binary search and follows two chains of links. Because the walks shorten the links, a chain costs O(log n) on average over all the queries. That is O(n log n + q log q + q log n) in all. The sorted rooms, the links and the answers take O(n + q) space.
