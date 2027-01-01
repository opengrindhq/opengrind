## Compare every pair of numbers

A pair may use its two swaps in several ways: both on one number, or one on each. Trying every way for every pair is a mess.

But a swap can be undone by swapping back. So it doesn't matter which number takes the swaps. If 1200 becomes 0210 and then 0012, the value 0210 is one swap from 1200 and one swap from 0012. Two swaps in total always pass through such a value in the middle.

To see it from both sides, write every number equally wide, with zeros in front. Written as 12, the smaller number has no zeros to swap, so it would never find 0210. The extra zeros add no new pairs. Swaps only need the places where two numbers differ, and those all lie inside the longer one.

Now each number gets a short list: itself, and every value one swap away. A number has at most seven digits, so that is at most 22 values. The picture below lists them for the fourth example.

<figure data-figure="one-swap"></figure>

Now a pair is easy to judge. Two numbers can be made equal exactly when some value is in both lists. That value is the one in the middle.

So compare the two lists of every pair. In the picture below, watch the green values: one of them is enough.

<figure data-figure="every-pair"></figure>

This is correct, because every pair is checked. With `d` digits, a list holds about d² values, so this takes O(n² · d²) time. The lists take O(n · d²) space. For 5,000 numbers that is about 12 million pairs, which is too slow. Most of them share nothing, like 124 and every other number above.

## Index earlier numbers by the values they reach

A pair only counts if the two numbers share a value. So we don't need to visit pairs at all. We can go straight from a value to the numbers within one swap of it.

Keep a hash map, a table that finds a row by its key in one step. Here the key is a value, and its row holds the earlier numbers within one swap of it. Each new number does three things:

1. It looks in the rows of its own values and collects the earlier numbers there.
2. It adds the times each of those numbers has been seen to the count.
3. It joins the rows of its own values, so later numbers can find it.

In the picture below, watch the blue rows. They are the only ones a number touches.

<figure data-figure="shared-value"></figure>

### Why each pair is counted once

A pair is counted only when its later number arrives, because only earlier numbers are in the table. And if the two share a value, the later number looks in that row, so no pair is missed.

Two numbers can share several values. 120 and 201 share three, so 201 finds 120 in three rows. Collecting the numbers in a set keeps it once. Counting it again in every row gives 16 on this example, where the answer is 6.

Equal numbers need care too. The set holds 201 once, though it came up twice. That is why we keep how many times each number has been seen. When 21 arrives, it meets 120 once and 201 twice, which makes 3 new pairs.

### Cost

A number has about d² values. Each row holds about d² different numbers at most, since a row's numbers are themselves one swap away from its value. So one number costs O(d⁴), and the whole run O(n · d⁴) time. With `d` at most 7, the time grows in step with `n`.

Each number joins about d² rows, so the table takes O(n · d²) space.
