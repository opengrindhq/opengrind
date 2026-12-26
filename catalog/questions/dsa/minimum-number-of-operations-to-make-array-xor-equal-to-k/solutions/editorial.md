## Check the parity of each place

There are many flips to choose from: any bit of any element. With 100,000 elements of 20 bits, one operation already has 2 million choices. Trying them all, several flips deep, is hopeless.

So look at what a flip does. Call the XOR of the whole array its total. Take one place, such as the 4s place. The total has a 1 there when an odd number of elements do. Whether a count is odd or even is called its parity.

The picture below uses `nums = [9, 4, 4]` and `k = 7`. Watch the total each time one bit is flipped.

<figure data-figure="flips"></figure>

One flip adds or removes a single 1 in one place. That swaps odd and even there, and touches no other place. It works in any element, even in a leading zero.

So we don't need to choose flips at all. We only need to count the places where the total and `k` disagree. The next picture does that for one place at a time.

<figure data-figure="each-place"></figure>

In code, `(x >> bit) & 1` reads one bit of `x`. The values and `k` are at most 1,000,000, so 20 places cover them all.

### Why it is correct

A place that disagrees must be flipped at least once, and one flip changes only one place. So we can't use fewer flips than there are such places. One flip fixes each of them, so we never need more.

If the total already equals `k`, nothing disagrees and the answer is 0.

### Cost

Each of the 20 places reads the whole array. That is 20 × n steps, about 2 million for the longest array. The 20 doesn't grow with n, so this is O(n) time, with O(1) space.

## XOR into k, then count the 1s

The first approach reads the array 20 times, once per place. One XOR works on every place at the same time, so a single pass is enough.

XOR gives a 1 exactly where two bits disagree. So `k ^ total` marks every place that needs a flip. We don't have to build the total first, because the order of XOR doesn't matter. Start `diff` at `k` and XOR each element into it.

The picture below runs this on the same array. Watch the two 4s: the second one undoes the first.

<figure data-figure="one-pass"></figure>

The number of 1s in the last `diff` is the answer.

### Three mistakes

Counting the 1s of `k` alone ignores the array. On `[6]` with `k = 6` it returns 2, but the answer is 0. The test `already-equal` catches it.

Counting the 1s of the total alone aims at 0 instead of `k`. On our array it returns 2, but the answer is 3. The test `popcount-of-xor-not-x` catches it.

Returning 1 whenever the total isn't `k` assumes that one flip fixes everything. On `[5, 0]` with `k = 0` two places disagree, so the answer is 2. The test `two-bits-off` catches it.

### Cost

One pass over the array is O(n) time. Counting the 1s of `diff` looks at 20 bits at most. We keep one number, so the space is O(1). Both approaches are O(n), but this one reads the array once instead of 20 times.
