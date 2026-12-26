## Insert each value at the front

It is easy to say where each value goes: the first goes last, and the last goes first. The hard part is getting it there without moving everything else.

The direct way reads `nums` from left to right and inserts each value at the front of a new list. Each value lands in front of all the ones read before it, which is the reversed order.

Watch the grid in the picture below. Orange cells are values that had to shift.

<figure data-figure="insert-front"></figure>

The answer is right, but making room at the front shifts every value already placed. For `n` values that is about n²/2 shifts, so the time is O(n²). For 100,000 values it is about 5 billion. The new list takes O(n) space.

## Copy from the back

The shifting comes from always writing at the front. Read `nums` from the back instead, and each value can go at the end of the new list, where nothing is in the way.

In the picture below, the reading moves left while the result grows to the right.

<figure data-figure="copy-back"></figure>

Start at place `n - 1`, not `n`: places count from 0, so place `n` is outside the list.

Each value is written once, so the time is O(n). The second list is as long as `nums`, so the space is O(n). This is what `nums[::-1]` does in Python.

## Swap the two ends, then move inward

The question accepts a new list, so the copy is a good answer. Can we do without the second list?

Look at the two ends. The first value belongs in the last place, and the last value belongs in the first. Each needs the place the other holds, so one swap finishes both.

Put a marker `left` on the first place and a marker `right` on the last. Swap the values under them, then move both one place inward. Stop when they meet or cross. Moving two markers toward each other like this is called two pointers.

Watch the white stretch shrink by two at every step.

<figure data-figure="swap-ends"></figure>

### Why it is correct

`left` is always as far from the start as `right` is from the end. So the value at `left` belongs at `right`, and the other way round. Everything outside them is finished and never touched again.

An odd length leaves one value without a partner. The picture below shows what happens to it.

<figure data-figure="odd-middle"></figure>

An empty list has no pair, and neither does a single value. The loop never starts, and the list comes back as it was.

### Where it goes wrong

A loop that counts its swaps can easily make one too many. On an odd length that does no harm: the middle value swaps with itself. On an even length it takes the middle pair a second time.

<figure data-figure="one-too-far"></figure>

The condition `left < right` stops in time for both.

Another wrong idea is to sort from largest to smallest. It passes on `1, 2, 3`, because that list is rising. On `3, 1, 2` it gives `3, 2, 1`, but the answer is `2, 1, 3`. Sorting looks at how big the values are. Reversing looks only at their places.

### Cost

There are `n // 2` swaps, and each takes constant work, so the time is O(n), the same as the copy. The saving is memory: only `left`, `right` and the two values being swapped are stored, so the extra space is O(1). The price is that the caller's list changes. If the old order is still needed, use the copy.
