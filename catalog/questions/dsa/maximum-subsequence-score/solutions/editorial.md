## Sort the allowed values for each limit

Two things decide a score, and they pull against each other. A large `nums1` value adds to the sum, but its `nums2` value may shrink the whole product.

Taking the `k` largest `nums1` values fails for that reason. With `nums1 = [5, 1, 1]`, `nums2 = [1, 9, 9]` and `k = 1`, it takes the 5 and scores 5. Taking a 1 scores 9.

So fix one of the two first. Pick a position and let its `nums2` value be the limit: the smallest `nums2` value we accept. Every position at or above the limit is allowed. Among those, the best sum is the `k` largest `nums1` values.

The picture below tries every limit on the fourth example. Watch which positions are allowed, and which three values are added.

<figure data-figure="each-limit"></figure>

This is correct. The best choice has some smallest `nums2` value, and we try that value as the limit. No product is too high either, because every chosen position is at or above the limit.

But each limit sorts up to `n` values again. That is O(n² log n) time and O(n) space, which is too slow for 100,000 positions.

## Sweep by nums2 with a heap of the best nums1 values

Most of that sorting is repeated. Lower the limit a little, and every position that was allowed stays allowed. One more joins them.

So take the positions in order of `nums2`, largest first. At each one, the limit is its own `nums2` value, and the positions passed so far are allowed. We only need to hold the `k` largest `nums1` values among them.

When a new value makes one too many, the smallest leaves. It can never be needed again: `k` larger values are held, and they stay allowed at every later limit.

Finding that smallest value fast is the job of a min-heap, a structure that keeps its smallest item in front. Keep a running total beside it, so no sum is worked out twice.

The picture below runs this on the same example. The pink band is as high as the limit, and every column passed reaches it. Watch the total grow while the limit falls.

<figure data-figure="falling-limit"></figure>

### Why nothing is missed

Every position sets the limit once, just as before, and the heap holds the same `k` values the sort would find. When `nums2` values are equal, that is true at the last of them. So the best score is the same, met in a different order.

Sometimes the new value itself leaves, as 1 does in the picture. Then the limit is lower than every `nums2` value actually chosen. The product is too low, never too high, and the same values already scored with a higher limit.

The trap is scoring before `k` values are held. With `nums1 = [0, 5, 0, 7]`, `nums2 = [2, 0, 3, 4]` and `k = 2`, the first position taken, position 3, gives 7 × 4 = 28 alone. The answer is 21, because two positions must be chosen.

The score can reach 10¹⁵, so use a 64-bit integer in C++ and Java.

### Cost

Sorting the positions takes O(n log n) time. Each position then joins the heap once and leaves at most once, for O(log k) each. So the whole is O(n log n) time. The order and the heap take O(n) space.
