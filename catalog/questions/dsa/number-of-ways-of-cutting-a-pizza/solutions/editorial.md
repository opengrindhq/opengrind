## Try every sequence of cuts

One cut is easy to check. The hard part is that each cut changes what is left for the next one, and there are many orders to cut in.

So do what the statement says. Try every horizontal cut and every vertical cut. Skip a cut when the strip it takes off has no apple. Otherwise ask the same question about what is left, with one piece fewer to make. When one piece is left, it counts as one way if it holds an apple.

A cut takes the top rows or the left columns. So what is left always reaches the bottom-right cell of the pizza. We call it a corner, and name it by its top-left cell.

Step through the picture, which makes 3 pieces. Watch for the crossed strip, and for the last pieces that have no apple. At the end, look at the two orange boxes.

<figure data-figure="every-cut"></figure>

This is correct, because every allowed cut is tried at every point. But a full-size pizza has 98 choices for the first cut alone, and up to 9 cuts to make. Time is O((rows + cols)^(k-1) · rows · cols), where the last part is the cost of looking for an apple. Space is O(k), for the calls that wait on each other.

## Table of ways for each corner

The orange boxes show the waste. Two different first cuts led to the same corner, and it was counted twice.

The ways to finish depend only on the corner and on how many pieces are still to make. How we got there doesn't matter. A 50 by 50 pizza has only 2,500 corners and k is at most 10. So count each corner once for each number of pieces, and keep the counts in a table. This is dynamic programming.

### Finding apples fast

We keep asking whether some block of cells holds an apple. Prepare a grid of running counts, called a 2D prefix sum. Box (r, c) holds the apples in the first r rows and first c columns.

Then four boxes answer for any corner. Take all the apples, less those above it, less those to its left. The apples both above and to the left were taken off twice, so add them back once. The picture does this for every corner, which also fills the table for one piece.

<figure data-figure="last-piece"></figure>

A strip works the same way. Only the four boxes change.

### Filling the table

For two pieces or more, add up the cuts that can come next. A horizontal cut leaves a corner straight below. A vertical cut leaves a corner straight to the right. Either way, one piece fewer is left to make. So each box adds up boxes below it and to its right, in the grid for one piece fewer.

Step through the picture. Watch corner (1, 0) with two pieces to make: a box in the one-piece grid is crossed out, because the cut that leads there gives someone an empty piece.

<figure data-figure="corners"></figure>

### Why it's correct

Every way has exactly one first cut, so adding over first cuts counts each way once. The counts read are for one piece fewer, and that grid is already full.

Both apple checks matter. Without the check on the strip, the crossed box is added and this pizza gives 3 instead of 2. Without the check on the last piece, `["A..", "A.."]` with k = 2 gives 3 instead of 1.

Reduce each count modulo 10^9 + 7 as you store it. In C++ and Java, add in a 64-bit integer: up to 98 counts are summed before the reduction.

### Cost

There are k · rows · cols boxes, and each looks at up to rows + cols cuts in constant time. That is O(k · rows · cols · (rows + cols)) time, at most 2.5 million cuts looked at. The table takes O(k · rows · cols) space. Keeping only the last two grids would cut that to O(rows · cols).
