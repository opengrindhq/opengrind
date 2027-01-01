## Rescan for every position

The two lists do different jobs. `nums1` says which positions count, and `nums2` says how much each one adds. Every position has its own set of smaller ones, so every position seems to need its own search.

Start with exactly that. For position `i`, let its `nums1` value be the limit. Collect the `nums2` value of every position below the limit. Sort those from largest to smallest, and add the first `k`. If there are fewer than `k`, add them all.

The picture below does this for the fourth example, where `k` is 3. Watch the blue positions: they are the ones allowed at that step.

<figure data-figure="each-position"></figure>

This is correct. Every value is positive, so the best sum always takes as many values as it may, and the largest ones.

But each position reads both lists again and sorts up to `n` values. That is O(n² log n) time and O(n) space, which is too slow for 100,000 positions.

## Sweep by nums1 with a heap

Look at how much of that work repeats. Anything smaller than 5 is also smaller than 7. So when the limit rises, every position that was allowed stays allowed, and a few more join.

So take the positions in order of `nums1`, smallest first. When we reach a position, every smaller one has already gone by. Of the `nums2` values that went by, we hold only the `k` largest, with their total. That total is the answer.

After a position reads the total, its own value joins. If that makes `k + 1` values, the smallest leaves. It is never needed again, because `k` values at least as large stay allowed at every later limit.

Finding the smallest quickly is the job of a min-heap, a structure that keeps its smallest item in front. The total changes with each value that joins or leaves, so no sum is worked out twice.

The picture below runs this on the same example. The pink band is as high as the limit. Each step shows the values held when the orange group reads its answer.

<figure data-figure="rising-limit"></figure>

### Why ties go together

Equal `nums1` values are not smaller than each other. So positions that tie form one group: first they all read the total, and only then do their values join.

In the picture, positions 0 and 3 tie at 5, and both read 100. Answering them one at a time breaks this. On `nums1 = [1, 1]`, `nums2 = [5, 6]` and `k = 1`, it returns `[0, 5]`, but the answer is `[0, 0]`.

### Why the total is right

At each group, the values that have gone by are exactly the ones with a smaller `nums1`. The heap holds the `k` largest of them, or all of them when there are fewer. That is the same choice the sort made for each position.

The sum can reach 100,000 × 1,000,000, which is 10¹¹. Use a 64-bit integer for it in C++ and Java.

### Cost

Sorting the positions takes O(n log n) time. Each value joins the heap once and leaves at most once, for O(log k) each. So the whole is O(n log n) time. The sorted order and the heap take O(n) space.
