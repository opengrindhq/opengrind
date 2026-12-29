## Union-find with a pointer per grid

An online station answers for itself. The hard lookup is an offline one: we need the smallest online station in its grid, and that station keeps changing.

The direct way is to walk the links from `x` at every lookup, visit its whole grid, and keep the smallest online station. That is correct. But one grid can hold 100,000 stations, and there can be nearly as many lookups. That is billions of steps.

Most of that work repeats. Links never change, so neither do the grids. We can work them out once, before the first query.

### Find the grids

Give each station a parent. At the start, each station is its own parent, which makes it a root. Read the links one at a time. From each end, follow parents up to a root. If the two roots differ, the link joins two grids, so point one root at the other.

The picture below reads the links of the fourth example. Watch the parent row: stations of one grid end up leading to one root.

<figure data-figure="join"></figure>

This is called union-find, or a disjoint set. The root only names the grid. Here it is 3, although station 1 is smaller.

### List each grid in order

Now take the stations from 1 to `c`, and add each one to its root's list. The picture below fills both lists. Because the stations arrive in increasing order, each list is sorted without a sort.

<figure data-figure="lists"></figure>

The smallest station of a grid is now the first in its list. It is tempting to store it and reply with it every time. The picture below shows what happens once that station goes offline.

<figure data-figure="stale"></figure>

### Move forward, never back

So the reply has to move on when stations go offline. Scanning each list from its front would find it, but every lookup would pass the same offline stations again.

They don't need a second look. **A station never comes back online, so once we pass it, we have passed it for good.** Keep one pointer per list, starting at the front. When a lookup needs it, move it past offline stations until it reaches an online one. The next lookup starts from there.

The picture below runs all the queries of the fourth example. Watch the marker, which is the pointer. It passes each station at most once. Sometimes it doesn't move at all.

<figure data-figure="walk"></figure>

### Why it's correct

Everything before the pointer is offline for good. The list is in increasing order. So the first online station the pointer reaches is the smallest one online. If the pointer reaches the end, nobody is left, and the reply is `-1`.

Station 4 shows why the pointer can wait. It goes offline while the pointer is still on 3, and nothing needs to happen. The pointer skips it later, if it ever gets there.

The near-miss is to take an offline station out of the network with its links. On `star-hub-offline` every link meets at station 5. With 5 cut out, station 1 seems to be alone, and its lookup returns `-1` where the answer is 2.

### Cost

With `m` links and `q` queries, the time is close to O(c + m + q).

- **Grids.** Each link and each station costs a walk or two up to a root. The walk points stations at their grandparent on the way, so later walks are short.
- **Queries.** One lookup may move its pointer a long way. But each station is in one list and is passed at most once, so all the moves together are at most `c`.

Scanning from the front instead would take over a billion checks on `chain-offline-in-order`.

The parents, lists, pointers and online flags take O(c) space.
