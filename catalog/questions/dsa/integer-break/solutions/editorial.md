## Try every first piece

We don't know how many pieces to use, or how big they should be. Two halves look natural, but 11 cut into 5 and 6 gives 30. Cut into 3, 3, 3 and 2, it gives 54.

The simplest way is to try everything. Pick a first piece and look at what is left, the rest. The rest may stay whole, or it may be cut again. Take the larger of the two and multiply it by the first piece.

The number itself is different: it must be cut. So only a rest may stay whole.

Step through the picture, which cuts 4. The first piece is purple and the rest is blue. Each step adds a tree of every way to cut that rest. Watch for the two orange boxes at the end.

<figure data-figure="tries"></figure>

Nothing is missed, because every cut has a first piece and each one was tried. But both orange boxes ask what a rest of 2 gives, and each was worked out from scratch. The repeats pile up fast: adding 1 to `n` doubles the work. That is O(2^n) time, and O(n) space for the call stack.

## Fill in the best product for every size

What a rest gives depends only on its size. So work out each size once, from small to big, and store it. This is dynamic programming.

For each size there are two numbers. One is the size kept whole. The other is its best product when cut. As a rest, it gives the larger of the two.

Step through the picture, which goes up to 8. The blue box is the better way to use each size. Each row of the grid tries every first piece, and the largest products turn green.

<figure data-figure="sizes"></figure>

Every rest is smaller than the size being filled, so its two numbers are already final. Take the larger of both. Using only the cut number breaks at once. A 1 can't be cut, so it would count as 0, and so would every product built on it.

Each size tries every smaller first piece. That is O(n²) time and O(n) space. With `n` at most 58, it is instant.

## Use as many threes as possible

Look at which sizes stayed blue on the top line. Only 1, 2, 3 and 4 are worth keeping whole. A 4 is the same as two 2s. Once `n` is above 4, a 1 is wasted: joining it to another piece gives more. So then we only need 2s and 3s.

Which of the two is better? The next picture cuts 9 into 2s, then compares them with 3s.

<figure data-figure="twos"></figure>

So three 2s never stay in a best answer, and it has at most two 2s. Everything else is a 3. This is a greedy approach: keep cutting off a 3.

The last picture does that on 13. Watch the product grow with every cut, and why it stops at 4.

<figure data-figure="threes"></figure>

### Why it's correct

Cutting a 3 off a piece `k` gives `3 × (k - 3)`. That is more than `k` whenever `k` is 5 or more. So every cut gains, and we stop when 2, 3 or 4 is left. That leaves at most two 2s, as a 2 or a 4.

Stopping at 4 matters. One more cut leaves a 1, and `3 × 1` is less than 4.

The numbers 2 and 3 need their own lines. They are worth more whole, but the question forces a cut. So 2 returns 1, and 3 returns 2.

### Cost

Each pass takes 3 off, so there are about `n / 3` passes. That is O(n) time. Only a few numbers are kept, so it is O(1) space.
