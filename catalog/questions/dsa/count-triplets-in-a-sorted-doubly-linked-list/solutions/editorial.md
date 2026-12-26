## Try every triplet

We need a count, so finding one triplet is not enough. We have to be sure about all of them.

The simplest way is to add up every one. Copy the values into a list. Pick a first node, then every pair of nodes after it. When the three values add up to the target `x`, that is a match, and the count goes up by one.

The picture below runs this on the first example, where the target is 4. The grid has one cell for every triplet.

<figure data-figure="every-triplet"></figure>

It is correct. The three nodes are always picked in list order, so each triplet gets exactly one sum.

But each sum settles only one cell. A list of 1,000 nodes has about 166 million triplets. That is O(n³) time, and O(n) space for the copied values. It also never uses the fact that the list is sorted.

## Fix the first node, then close in on the rest

Fix one node as the first of the triplet, the one with the smallest value. The other two come after it, and those nodes are sorted.

So put left on the node just after it and right on the tail. These are the smallest and the largest values left. Add the three values and look at the sum:

1. **Too big.** Left is the smallest partner right can have. Any other partner gives a bigger sum, so right is in no match. Move it back along `prev`.
2. **Too small.** Right is the largest partner left can have. Any other partner gives a smaller sum, so left is in no match. Move it forward along `next`.
3. **A match.** Count it. No value repeats, so each of the two has found its only partner. Move both.

Stop when left and right meet or cross. Then fix the next node and put right back on the tail.

Watch the grid in the picture below. One sum can cross out the rest of a row, the rest of a column, or both. Eight sums settle all 20 triplets.

<figure data-figure="walk-in"></figure>

Moving two positions toward each other like this is called two pointers.

### Why nothing is missed

Left or right moves only when that node can't be in another match with this first node. So no match is lost. Each triplet has one smallest node, so it is counted only under that one.

### Don't stop at a match

One first node can have several matches. The picture below shows a version that leaves the first node after one match. The test `trap-several-pairs` catches it.

<figure data-figure="one-match-each"></figure>

### Don't skip two neighbours

Left and right can end up side by side. They are still two different nodes, so they need a sum. The test `three-adjacent` catches a version that skips it.

<figure data-figure="neighbours-skipped"></figure>

After a match on two neighbours, left and right swap sides. Nodes have no positions to compare, so the loop checks two things: left and right are the same node, or left is the node after right.

Those checks also cover a first node with fewer than two nodes after it. No sum is taken, so a list of one or two nodes gives 0.

### Cost

Finding the tail takes one walk. For each first node, every sum moves left or right, so there are fewer than n sums. That is O(n²) time, at most about 500,000 sums for 1,000 nodes. We keep only a few nodes and numbers, so the space is O(1).
