## Search outward from the start

The given route may wander, so its length says little about how far away it ends. And several shortest routes can reach the same cell, but only one of them is wanted.

First find the finish: count the letters, and you know its x and y. Then try routes from the start, shortest first. Keep them in a line. Take the front route and see which cell it ends on. If that isn't the finish, add E, N, S and W to it in turn. Put each longer route at the back, but only if it reaches a new cell.

The picture below runs this on the moves `NSNE`. Watch the order of the line, and why `NE` never joins it.

<figure data-figure="spread"></figure>

This search is called breadth-first search. Routes wait in order of length, so the first to arrive is a shortest one. Routes of the same length wait in letter order, because each route adds its letters in the order E, N, S, W. So the first to arrive is also the smallest.

It is correct, but it visits far too much. Say the finish is `d` steps away. The search can check about `2d²` cells on the way. For 100,000 E moves that is about 20 billion. Only routes of two lengths wait at once, a few times `d` of them, each up to about `d` letters. So it takes O(n + d³) time and O(d²) space, where `n` is the number of moves.

## Net moves, then letters

The search learns nothing we can't count. A move changes only x or only y, by one. An E and a W undo each other, wherever they stand in the string, and so do an N and an S.

So the whole walk comes down to two numbers. The picture below walks the first example. Watch x and y: some letters only take back an earlier one.

<figure data-figure="walk"></figure>

The finish is at x = -1, y = -2. Any route there needs at least one W and two S. A route with exactly those letters gets there, so the shortest length is three.

Now only the order is left to choose. The moves can be made in any order and still end on the same cell. So write the needed letters in letter order: every E, then every N, every S and every W. The next picture does that.

<figure data-figure="lay"></figure>

### Why nothing beats it

A shortest route has no letter to spare. It uses exactly the letters the finish needs, so every shortest route is a reordering of the same letters. Among those, compare the first place where two routes differ. Ours has the smallest letter still unused there, so ours comes first.

The trap is the order we say directions in. North, east, south, west puts N before E. On `NNEE` that gives `NNEE`, but the answer is `EENN`.

E and W are never both needed, because x can't be above and below 0 at once. The same goes for N and S. So at most two of the four letters are written.

### Cost

Reading the moves takes one pass, and the answer is never longer than `moves`. That is O(n) time. Besides the answer, only x, y and a few small values are kept, so it is O(1) extra space.
