## Sort by how often each barcode appears, then interleave

A barcode with one copy can go almost anywhere. The hard one is the barcode with the most copies, because every copy needs a different barcode beside it.

We could try every order until one works. But ten different barcodes already have over 3 million orders, so we want to build a good row directly.

Here is one way to keep equal barcodes apart. Sort the list, so that equal barcodes sit together in a block. Then put the list into positions 0, 2, 4 and so on. When the even positions are full, carry on at 1, 3, 5. Copies that follow each other in the list now land two positions apart.

That is almost right. The picture below sorts by value first, on `1, 1, 1, 2, 2, 2, 2`. Watch where the 2s end up.

<figure data-figure="by-value"></figure>

The block of 2s started late, so it was split between the two fills. It was also long enough to come back round to itself.

So the longest block must go first. Count each barcode, and list the blocks from most common to least common. The picture below runs this on the same barcodes. Its brackets show how many copies of one barcode can fit.

<figure data-figure="most-first"></figure>

### Why it's correct

Let `half` be the number of even positions, `n / 2` rounded up. A valid row exists, so no barcode has more than `half` copies.

Here the 2s filled every even position alone. When the first block is shorter, the next one is split between the fills. The picture below shows that case. The bracket covers the list items from a barcode's right neighbour to the barcode itself.

<figure data-figure="carry-over"></figure>

Take any odd position with a barcode on both sides. The nearer of its two neighbours, counted along the list, starts a stretch of exactly `half` items. The other neighbour is one item further back. So two copies can touch only if their block has `half` copies and is split between the fills.

That can't happen. If the first block has `half` copies, it fills the even positions exactly, and every later block is on odd positions only. If it has fewer, so does every other block.

### Cost

Counting and filling each touch every barcode once. Sorting the different barcodes takes the most time: up to `n` of them, so O(n log n). The counts, the list and the new row take O(n) space.

### Building it from left to right

You can also choose one barcode at a time. At each position, take the barcode with the most copies left that isn't the one just placed. A max-heap, which hands over the biggest count first, makes each choice O(log n). It gives a valid row too, in the same O(n log n) time.
