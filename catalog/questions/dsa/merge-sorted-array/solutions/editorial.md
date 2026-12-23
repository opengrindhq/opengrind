## Copy in and sort

All the values have to end up in `nums1`, and it has just enough room for them. The hard part is getting them in order without losing one on the way.

The simplest way puts the order off. Copy `nums2` into the free slots, then sort the whole list. The picture below does this on the last example.

<figure data-figure="sort-all"></figure>

It is correct, because a sort puts any list in order. With `m + n` values, it takes O((m + n) log(m + n)) time. The sort may also need up to O(m + n) extra space, depending on the language.

But look at the list just before the sort. It is two parts, and each is in order already. We can use that.

## Fill from the back

In two sorted lists, the smallest value waiting is at the front of one of them. So a merge usually compares the two front values, writes the smaller one, and moves on. That fills the result from the front.

Here the front of `nums1` is not free. The picture below tries it anyway.

<figure data-figure="from-front"></figure>

The first write already destroys a 3 that was still waiting. We could save a copy of `nums1` first, but that takes O(m) extra space.

The free slots are at the back. So turn the merge around, and place the largest value first. It is the last value of one of the lists, and it belongs in the last slot.

Keep three positions. `i` is the last value waiting in `nums1`, and `j` is the last one waiting in `nums2`. `write` is the last free slot. Copy the larger value to `write`, then step back.

In the picture below, watch the gray slots in the lower `nums1`. There is one for each value still waiting in `nums2`.

<figure data-figure="from-back"></figure>

Walking two lists with a position in each is one kind of two pointers.

### Why nothing is lost

At the start, `nums1` has `n` free slots and `nums2` has `n` values waiting. A value from `nums2` uses up one of each. A value from `nums1` fills one free slot and leaves its old one free. So the two counts stay equal.

While `nums2` has a value waiting, there is a free slot, and `write` is on it. No write can land on a value we still need.

### When one list runs out

If `nums1` runs out first, the rest of `nums2` still has to be copied. The last step above does that. Stopping too early is a common slip: on `nums1 = [10, 11, 12, 0, 0, 0]` and `nums2 = [1, 2, 3]`, the 1, 2 and 3 never arrive.

If `nums2` runs out first, there is nothing left to do. The picture below shows why, on the third example.

<figure data-figure="early-stop"></figure>

That is why the loop only asks whether `nums2` has a value left.

### Cost

Each step fills one slot for good, and there are at most `m + n` to fill. Each step is one comparison and one copy, so the time is O(m + n). Only three positions are stored, so the extra space is O(1).
