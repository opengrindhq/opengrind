## Measure every threshold

Take each position `i` in turn and let its `nums2` value be the smallest one allowed. Every position with a `nums2` value at least that big is allowed. Sort those `nums1` values from largest to smallest, add up the largest `k`, and multiply by `nums2[i]`. The best result over all positions is the answer.

This is correct: no product is larger than a score that can really be reached, and for the best selection the product at its smallest nums2 value is exactly its score. But every position needs its own sort of up to `n` values, so the work is O(n^2 log n) time, with O(n) space.

## Sweep by nums2 with a heap of the best nums1 values

Sort the positions by `nums2`, largest first. Walk through them in that order and keep a min-heap of the `nums1` values you hold, together with their running total. Each new position adds its `nums1` value. If the heap now holds more than `k` values, remove the smallest one from both the heap and the total. Whenever the heap holds exactly `k` values, the current `nums2` value is the smallest one in play, so the score is the total times it.

Walk through example one: `nums1 = [2,4,1]` and `nums2 = [3,1,5]`, with `k = 2`. Sorted by `nums2` descending, the positions are 2, 0, 1. Position 2 goes in: the heap holds `{1}`. Position 0 goes in: the heap holds `{1, 2}`, total 3, and the score is `3 × 3 = 9`. Position 1 goes in: the heap holds `{1, 2, 4}`, so 1 leaves, and the total is 6. The score is `6 × 1 = 6`, which is less than 9. The answer is 9.

Sorting costs O(n log n), and each heap step costs O(log k). The method is O(n log n) time and O(n) space.
