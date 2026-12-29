## Try every pair of cuts

Checking one way to cut the string is easy. The hard part is that a string of 100,000 characters has about 5 billion ways to place two cuts.

Start by trying them all. Fix the first cut, then try every place after it for the second. Count the ones in the three pieces, and keep the pair if the counts are equal.

The picture below does this on the first example. Each row of the grid is one first cut, and each column is one second cut. Watch the shape the green cells make.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the count is right. But there are about n²/2 pairs, and each one reads the string again. That is O(n³) time, far too slow for a long string. The list of second cuts that work takes O(n) space.

## Multiply the two gaps between the ones

The green cells made a full square. Three first cuts work, three second cuts work, and every pair of them works. So we never need to try pairs. We need two numbers.

Here is why. If the string has six ones, each piece must hold two. Reading from the left, the first piece takes the first two ones, the middle piece the next two, and the last piece the rest. Which ones go together is already decided.

A cut can only fall between the last one of a piece and the first one of the next. Sliding it there hands zeros from one piece to the other. No piece gains or loses a one. The picture below shows both gaps on the last example.

<figure data-figure="slide"></figure>

Separate choices multiply. That is called the multiplication principle.

### Counting the places

Read the string once and write down the position of every one. With `k` ones, each piece gets `share = k / 3`. If `k` doesn't divide by three, the answer is 0.

The first gap runs from the one at `ones[share - 1]` to the one at `ones[share]`. The cut can fall right after the first of these, or after any zero before the second. So the number of places is the difference of the two positions. The second gap works the same way, one share later. In the picture below, watch how the groups in the list pick out the two gaps.

<figure data-figure="measure"></figure>

The places are not the zeros. A gap with `z` zeros has `z + 1` places. On `111`, the test `three-ones`, both gaps hold no zeros. Multiplying zeros returns 0, but `1|1|1` is a way to cut it.

### When there are no ones

With no ones, there are no gaps to measure. Every piece holds zero ones wherever the cuts fall, so any two different places work.

<figure data-figure="no-ones"></figure>

The green cells are a triangle this time, not a square, so we can't multiply. The second cut must come after the first, and its places depend on where the first one fell. A string of `n` characters has `n - 1` places for a cut. Choosing two of them gives `(n - 1) × (n - 2) / 2` ways. For six zeros that is 5 × 4 / 2 = 10.

Returning 0 here is the usual mistake. The test `three-zeros` catches it: `000` has one way.

### Cost

One pass finds the ones, and the rest is a few sums. That is O(n) time. The list of positions takes O(n) space.

The product of the gaps can reach about 2.5 billion, and `(n - 1) × (n - 2)` about 10 billion. A signed 32-bit integer holds neither. Multiply in 64 bits, then take the result modulo 10^9 + 7.
