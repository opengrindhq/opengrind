## Try every set of cells, smallest first

Counting islands is routine. The hard part is choosing which cells to turn to water, and knowing when to stop looking.

Start with the plain way. Each day turns one land cell to water, so a plan for `k` days is a set of `k` land cells. Try the empty set, then every single cell, then every pair, and so on. For each set, turn its cells to water and count the islands. The first set that leaves a count other than one gives the answer.

To count islands, take any land cell not seen yet. Walk from it to every land cell it reaches through shared sides, then repeat from the next unseen cell. Each walk covers one island. This walk is called a flood fill.

The picture below runs this on the third example, a two by two block. Watch the last pair: its two cells left over touch only at a corner.

<figure data-figure="try-sets"></figure>

It is correct, because every smaller set was tried first. But `L` land cells have 2 to the power `L` sets, and nothing here says how large a set we may need. Going through every set of size `k` costs O(L^k × mn) time. The copy of the grid takes O(mn) space.

## Turn each cell once, then answer two

We never need a third day, because two days can always cut off one chosen cell: the first land cell you meet reading row by row.

No land lies above it or to its left, or you would have met that land first. So it has at most two land neighbours, on its right and below. The picture below turns both to water on the fourth example.

<figure data-figure="cut-off"></figure>

So the answer is 0, 1 or 2, and two of those are easy to test. If the grid doesn't start with exactly one island, the answer is 0. Otherwise turn each land cell to water, one at a time, and count again. If any count is not one, the answer is 1. If none is, the answer is 2.

The picture below walks the first example. Watch the moment the island falls into two tints.

<figure data-figure="one-flip"></figure>

When no single cell works, the loop ends and the code returns 2 without trying any pair. The two by two block above is like that: all four single cells failed.

### Why two is always enough

Cutting off the first cell needs other land left over, so check the small islands too.

- One cell: turn it to water. No land is left, and zero islands counts as disconnected. That is one day.
- Two cells: turn both to water, which is two days.
- The first cell and both its neighbours, with nothing else: turn the first cell itself. The two neighbours touch only at a corner, so one day splits them.

Every other island has land left after its first cell is cut off, so there are at least two islands.

### Count anything but one

Test for "not exactly one island", never for "two or more". On `lone-cell`, a grid with a single land cell, one turn leaves zero islands. Code that waits for two islands misses it and returns 2, but the answer is 1.

### Cost

There are at most `mn` land cells to turn, and each count visits every cell once. That is O((mn)²) time. On a 30 by 30 grid it is at most 901 counts of 900 cells, about 800,000 cell visits. The changed copy of the grid and the walk take O(mn) space.
