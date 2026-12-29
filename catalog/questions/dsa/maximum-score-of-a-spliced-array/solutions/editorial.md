## Try every stretch

A swap moves values both ways, so it can help one array only by hurting the other. And the best stretch may have to carry a few bad positions to reach the good ones.

Start with one swap. The picture below swaps positions 1 and 2 of the first example, and follows the two sums.

<figure data-figure="one-swap"></figure>

Call `nums2 - nums1` at a position its difference. Swapping a stretch adds its differences to the sum of `nums1`, and takes the same amount from the sum of `nums2`. So we never need to rebuild the arrays.

The simplest way is to try every stretch. Fix a start, stretch it one position at a time, and add each difference as it joins. Keep the best gain for each array. Watch for the green box and the orange one.

<figure data-figure="every-stretch"></figure>

It is correct, because no stretch is skipped. But 100,000 positions have about 5 billion stretches. That is O(n²) time and O(1) space, which is too slow.

## Best stretch in each direction

Take one array first, `nums1`. We want the stretch whose differences add up to the most.

The rows of the triangle add the same differences again and again. Compare two stretches that end at the same position instead. The picture below does that on the second example.

<figure data-figure="front"></figure>

Both stretches take in the same differences from there on. So **a front that adds up to less than zero only holds a stretch back**, and we can drop it for good.

That leaves one open stretch to keep as we walk. Add each difference to its change. If the change falls below zero, drop the stretch and start fresh from 0 at the next position. Keep the best change seen in a variable of its own.

<figure data-figure="lift-first"></figure>

This is Kadane's algorithm, run on the differences.

### The other array

The larger sum may come from `nums2` instead. For that array every difference changes sign, and the same walk finds its best stretch.

<figure data-figure="lift-second"></figure>

The code does both walks in one loop. Add each best gain to its own array's sum, and return the larger result.

Skipping the second walk is the usual mistake. On `nums1 = [1, 2, 2]` and `nums2 = [5, 1, 8]`, lifting `nums1` reaches only 14. Swapping position 1 lifts `nums2` to 15.

### Why nothing is missed

Every stretch ends somewhere, so it is enough to know the best change ending at each position. Could another start do better than the open stretch's?

- **An earlier start** carries a dropped front, or the last part of one. That part is below zero too, since what came before it was not. Without it, the stretch does better.
- **A later start** leaves out the first positions of the open stretch. Their change was never below zero, or we would have dropped them. So leaving them out can't help.

Swapping nothing is covered, because both best gains start at 0.

### Cost

Each position takes a few additions and comparisons, so this is O(n) time. We keep two sums, two open changes and two best gains, so it is O(1) space.
