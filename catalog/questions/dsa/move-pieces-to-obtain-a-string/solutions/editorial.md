## Match the k-th piece by scanning

One move is easy to make. The hard part is that a long row allows a huge number of move orders, and most of them lead nowhere useful.

So don't make the moves. Ask where each piece must end up. A piece steps only into an empty cell, so it never passes another piece. The first piece of `start` must therefore become the first piece of `target`, the second must become the second, and so on.

Each such pair needs two checks:

1. The two pieces are the same letter.
2. The piece can travel that way. An `L` can't end further right than it started, and an `R` can't end further left. Staying put is fine.

The simplest way to find a partner is to count. For the third piece of `start`, read `target` from its first cell until you have passed three pieces. The picture below does this for every piece of the fourth example. Watch the coloured cells: how often is the front of `target` read?

<figure data-figure="rescan"></figure>

At the end, count the pieces of `target` too. It must not have one left over.

The answer is right, but the first cells are read again for every piece. On this example the four scans read 19 cells of a string that has 8. When every cell of a string of length `n` holds a piece, the scans read about n²/2 cells. For 100,000 cells that is 5 billion.

That is O(n²) time. The list of cells that hold a piece takes O(n) space.

## Walk both strings together

The next partner always comes after the last one, because the pieces keep their order. So no scan has to start again from the front. It can go on from where the last one stopped.

Keep one position in `start` and one in `target`. Move both forward past the empty cells, check the two pieces they land on, then step both on. Two positions that walk like this are called two pointers.

The picture below does this on the same example. Watch the lines: they lean left or right, but they never cross. The bracket under `target` shows that each cell is read only once.

<figure data-figure="walk"></figure>

### When a pair fails

In `_L__R` and `L__R_` the letters match, but the `R` would have to go left. Comparing only the order of the pieces misses this.

<figure data-figure="wrong-way"></figure>

In `_LR_L` and `L_L_R` the second pieces differ. Matching each `L` with an `L` and each `R` with an `R` misses this, because every piece seems to go the right way.

<figure data-figure="wrong-order"></figure>

One string can also run out of pieces first. In `L_` and `LR`, the `R` has no partner, so the answer is `false`. When either string runs out, check that the other has run out too.

### Why passing pairs are enough

If a pair fails, no moves can help. If every pair passes, the moves can always be made in a safe order:

- First slide each `L` to its cell, starting with the leftmost `L`.
- Then slide each `R` to its cell, starting with the rightmost `R`.

The cells in `target` are in the same order as the pieces. So when a piece's turn comes, only empty cells lie between it and its place.

### Cost

Each position only moves forward, at most `n` cells. That is O(n) time. We store two positions and one letter, so it is O(1) space.
