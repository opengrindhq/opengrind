## Merge pieces with union-find

It's hard to see which cables are free to move. The input is only a list of pairs, and a pair doesn't say whether it holds the network together.

The direct way is to try every move, then every second move, and stop when all computers can reach each other. Each move has a choice of cable and a choice of new place, so the number of plans explodes. No real network is small enough.

### What a move can do

Call a group of computers that can reach each other a piece. A move can join at most two pieces into one. So `c` pieces need at least `c - 1` moves.

That many moves is enough if each one uses a spare cable. Three cables are enough to hold four computers together, so in the fourth example two of the five can be unplugged together. Which two depends on the three you keep. The picture below takes out the orange ones. One end of each moves to a new piece. Computers 0 to 3 stay linked, and each move brings in one more piece.

<figure data-figure="spare"></figure>

So we need two facts: how many pieces there are, and whether enough cables are spare.

### Count the pieces

Start with no cables. Every computer is a piece of its own, so `pieces` is `n`. Now read the cables one at a time.

- **The ends are in two pieces.** The cable joins them, and `pieces` drops by one.
- **The ends are already in one piece.** Earlier cables link them, so this cable is spare and `pieces` stays the same.

To tell the two cases apart, let each computer point at a parent in its piece. A computer that is its own parent is a root, and it names the piece. Follow parents from each end to its root. Different roots mean different pieces, and pointing one root at the other joins them. This structure is called union-find, or a disjoint set.

The picture below runs it on the same example. Watch `pieces`: it drops on each blue cable and stays put on each orange one.

<figure data-figure="merge"></figure>

### Are there enough spares?

There is no need to count them. Every join uses one cable and removes one piece, so going from `n` pieces to one takes `n - 1` joining cables. With fewer than `n - 1` cables in all, no plan works, and the answer is `-1`.

With `n - 1` or more, there are always enough. Getting down to `c` pieces used `n - c` cables. That leaves at least `c - 1` spare, one for each move. So the answer is `pieces - 1`.

Two shortcuts look close, and each fails on a test:

- **Skip the cable check.** On `not-enough-cables`, three pieces are left but only one cable is spare. The picture below shows the code promise two moves it can't make.
- **Count every cable as a join.** On `two-triangles`, `n` minus the cables, minus one, gives `-1`. Two of the six cables close loops, so two pieces are left and the answer is 1.

<figure data-figure="too-few"></figure>

### Cost

Each of the `m` cables costs two walks up to a root. On the way, the code points computers it passes at their grandparent, so later walks are shorter. This is called path halving. In the run above, it left computer 0 pointing straight at 3.

The time is O((n + m) log n) at worst, and close to linear in practice. Hanging the smaller piece under the larger one as well would make it nearly linear always. The parents take O(n) space.
