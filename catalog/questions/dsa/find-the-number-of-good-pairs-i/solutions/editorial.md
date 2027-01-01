## Test every pair

The rule mixes three numbers: one from `nums1`, one from `nums2`, and `k`. It is easy to lose `k`, or to divide the wrong way round.

So take one pair and go slowly. Call the `nums1` number `a` and the `nums2` number `b`. First work out the number we divide by, `divisor = b * k`. Then divide `a` by it and look at what is left over. The `%` operator gives that remainder. If it is 0, the division is even and the pair is good.

Take 8 from `nums1` and 2 from `nums2`, with `k = 2`. The divisor is 2 × 2 = 4. 8 ÷ 4 leaves 0, so the pair is good. With 3 instead of 2, the divisor is 6. 8 ÷ 6 leaves 2, so that pair is not good.

Whether a pair is good depends on that pair alone. So go through `nums1`, and for each number go through all of `nums2`. Add 1 to the count each time the remainder is 0.

The picture below runs this on the second example. The grid has one cell for every pair, and each step writes that pair's remainder in its cell. Watch for the zeros.

<figure data-figure="every-pair"></figure>

The grid ends with three zeros, so the answer is 3.

### Why it's correct

Every position of `nums1` meets every position of `nums2` exactly once. So no pair is missed, and none is counted twice. Repeated values need no special care, because each position gets its own row or column.

Two slips give a wrong count:

- **Leaving out `k`.** With `nums1 = [4]`, `nums2 = [2]` and `k = 4`, the divisor is 8. 4 ÷ 8 leaves 4, so the answer is 0. Testing 4 against 2 alone counts the pair.
- **Dividing the wrong way round.** With `nums1 = [3, 5]`, `nums2 = [6, 10]` and `k = 1`, every divisor is larger than every `nums1` number. None divides evenly, so the answer is 0. Testing `divisor % a` instead returns 2, because 3 divides 6 and 5 divides 10.

### Cost

Let `n` be the length of `nums1` and `m` the length of `nums2`. There are `n × m` pairs, and each takes one multiplication and one remainder. That is O(n × m) time. With at most 50 numbers in each list, it is at most 2,500 checks, which is instant.

We keep only the count and the current pair's numbers, so the space is O(1).
