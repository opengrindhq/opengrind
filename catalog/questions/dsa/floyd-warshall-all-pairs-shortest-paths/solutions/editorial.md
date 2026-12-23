## Allow each town as a stop, one at a time

The road between two towns may be longer than a trip with stops, and we don't know which stops, or how many.

The plain way is to follow every route between every pair. Between two of 100 towns there are more routes than any computer could follow. Most of that work is repeated: the same middle stretch is measured again for every pair that uses it.

So don't look for whole routes. Ask which towns a trip may stop at, and let them in one at a time.

- With no stops allowed, the shortest trip for a pair is its direct road, if it has one.
- Now also allow stops at town `k`. A trip that stops there is a way to `k`, then a way on from `k`. Both parts are already in the table, because they only use the earlier stops.

So each pair needs one check: is `dist[i][k] + dist[k][j]` shorter than `dist[i][j]`? If it is, store it.

The picture below runs this on the fourth example. Orange marks the stop, with its column and row. Grey towns are the earlier stops, and each green cell is the sum of the two blue ones. Watch town 0 to town 3: it gets a length on one turn and a shorter one on the next. That second trip has two stops, yet it still takes one sum.

<figure data-figure="turns"></figure>

This method is called Floyd-Warshall. It is dynamic programming: each turn builds on the table the turn before left behind.

### Why nothing is missed

Take the shortest trip for any pair, and look at the last of its stops to get a turn. By then, the parts on each side of it are already in the table. That turn adds them up. Road lengths are never negative, so a shortest trip never needs to visit a town twice.

Changing the table in place is safe too. On town `k`'s turn, its own row and column can't get shorter, because the way from `k` to itself is 0.

A missing road needs care. Its `-1` would look like a very short road in a sum, so the table holds a huge number instead, drawn as ∞. It goes back to `-1` at the end.

### The loop order that breaks it

The stop has to be the outermost loop. It is tempting to pick a pair first, then try every stop for it. The picture below does that on the test `ordering-trap`, where the towns form a chain.

<figure data-figure="too-early"></figure>

The first pair is settled before the parts it needs are known, and it is never tried again.

### Cost

There are `n` turns, and each checks `n × n` pairs once. That is O(n³) time, about a million checks for 100 towns. The table takes O(n²) space.
