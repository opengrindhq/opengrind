## Flip each zero and measure its island

One flipped zero can join up to four islands. From the zero alone, you can't tell how large they are.

The simplest way is to try it. Flip a zero to a 1. Start from that cell and walk to every 1 you can reach by stepping up, down, left or right. This walk is called a flood fill. Count the cells, put the zero back, and move on to the next one.

The picture below does this on the first example. Watch the island in the right column: three different zeros walk it again.

<figure data-figure="flip-each"></figure>

It is correct, because every possible flip is measured. If the grid has no zeros, there is nothing to flip and the answer is `n × n`.

But there can be about n² zeros, and each walk can cover n² cells. That is O(n⁴) time. The walk remembers the cells it has seen, so it takes O(n²) space.

## Label the islands once, then add up each zero's neighbours

Flipping a zero joins the islands on its four sides. It changes nothing else. So the new island is the flipped cell plus those whole islands, and we only need to know their sizes.

### Count every island once

Scan the grid. When you meet a 1 with no label, it belongs to an island you haven't seen. Flood fill from it, give the whole island the next label, and count its cells. Label 0 is kept for "no island".

In the picture below, watch the row of sizes. It grows only when a new island is found.

<figure data-figure="label-once"></figure>

### Add up the sides of each zero

Now visit each zero. Read the labels on its four sides, look up their sizes, and add 1 for the flipped cell. The picture below continues the same run.

<figure data-figure="combine"></figure>

The centre zero and the bottom-right zero both reach 5. These are the same totals that brute force found, but no island was walked again.

### Count an island once per zero

One island can touch a zero on several sides. The picture below shows what goes wrong if you add a size for every side. The grid has four cells, yet the total comes to 7.

<figure data-figure="once-per-side"></figure>

So collect the labels in a set, which keeps each one once, and then add the sizes.

### Why nothing is missed

Any 1 connected to the flipped cell is reached through one of its four sides. So it lies in an island whose label we read. Different labels mean separate islands, so no cell is counted twice.

Start the best answer at the largest size already found. That covers a grid with no zeros, where the second pass has nothing to try. A grid with no 1s needs no special case: a zero with no island beside it totals 1.

### Cost

The first pass labels each cell at most once and looks at its four sides. The second reads at most four labels for each zero. Both are constant work per cell, so this is O(n²) time. The labels, the sizes and the flood fill's queue take O(n²) space.
