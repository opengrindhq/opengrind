## Check every triplet

A triplet needs a big number, then a small one, then another big one. The biggest number may come too late to go first, so we can't just pick by size.

The sure way is to try every triplet. For positions `i < j < k`, work out `(nums[i] - nums[j]) * nums[k]` and keep the largest value. Start the best value at 0, so a list with only negative triplets returns 0.

The picture below does this on the fourth example. The grid holds `first − second` for every pair that still has a number after it. Each step takes one first number and fills its row.

<figure data-figure="every-triplet"></figure>

No triplet is skipped, so it is correct. But 100,000 numbers make about 167 trillion triplets. That is O(n³) time and O(1) space, which is far too slow.

## Best so far in one pass

Fix the third number and look back. Every pair before it gets multiplied by the same number. The picture below takes 5 as the third number and lines up the six pairs before it.

<figure data-figure="same-third"></figure>

The third number is always positive, so the pair with the largest difference gives the largest value. That one difference is all we need to remember about the pairs.

Finding it is the same idea again. Fix the second number. The best first number for it is the largest one before it.

So walk the list once, carrying the largest number so far and the largest difference so far. Each number does three things, in this order:

1. As the third number, multiply it by the largest difference so far, and keep the best value.
2. As the second number, take it from the largest number so far, and keep the largest difference.
3. As a first number for later pairs, update the largest number.

The picture below runs this on the fourth example. Each step uses the orange difference first. Then it makes one new pair, in blue, and crosses out every pair that can't win.

<figure data-figure="one-walk"></figure>

Watch what happens at 9. It becomes the largest number, but the pair 6 − 4 stays, because 9 has no second number yet. When 2 arrives, 9 − 2 = 7 takes over.

The largest value seen so far, carried along in one pass, is called a running maximum. Here there are two, and one feeds the other.

### Why nothing is missed

A pair is dropped only when another pair, already complete, has a difference at least as large. Every later number does at least as well with the kept pair. So each number, on its turn as the third, meets its best pair.

The order of the steps matters. If a number updates the difference before it is scored, it can be the second and the third number at once. On `[9, 5, 1]` that mistake returns 20, but the answer is 4.

The kept pair doesn't have to sit right before the third number. On `[9, 1, 5, 13]` the best triplet skips over the 5: (9 − 1) × 13 = 104. Pairing 13 only with the number next to it gives 52.

### Cost

Each number takes constant work, so this is O(n) time. Three numbers are kept, so it is O(1) space. The answer can be close to a trillion, so C++ and Java need 64-bit integers.
