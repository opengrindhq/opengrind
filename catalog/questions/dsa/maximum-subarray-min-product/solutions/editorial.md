## Try every subarray

Taking in more values makes the sum grow, but one small value can drag the whole product down. We can't tell by looking which subarray strikes the best balance.

So start by measuring them all. Fix a start, then take in one more value at a time. Keep the smallest value and the sum as you go, and multiply them.

The picture below does this on the fourth example, `[2, 5, 3, 3]`. Its grid has a cell for every subarray: the row is the start, the column the end. Notice when a product falls along a row.

<figure data-figure="every-subarray"></figure>

No subarray is skipped, so the answer is right. But 100,000 values have about 5 billion subarrays. That is O(n²) time and O(1) space, which is too slow.

## Stretch each value with a monotonic stack

A product fell only once along a row, when a smaller value came in. While the smallest value stays the same, taking in more can only help, because every value is positive.

**So let each value be the smallest in turn, and stretch its subarray as far as it can go.** Only a smaller value stops it. The picture below shows how much that saves: each product rules out every shorter subarray that keeps the same value smallest.

<figure data-figure="widest"></figure>

Four products replace ten. Now we need each value's two limits, and the sum between them, without scanning.

### Find the left limits

Walk from left to right and keep a stack of the values that could still stop a later one. When a value arrives, pop everything that is not smaller than it. It is at least as small as those, and closer to all that follows, so they are never needed again.

What is left on top is the nearest smaller value. The limit is one position past it. Below, watch the first 3 pop the 5 and stop at the 2.

<figure data-figure="left-reach"></figure>

The values on the stack always rise from bottom to top, so it is called a monotonic stack.

### Find the right limits

The same walk from the other end finds what stops each value on the right.

<figure data-figure="right-reach"></figure>

### Find each sum

Adding up every stretch again would bring back the slow scan. Instead, make one row of **prefix sums** first: the sum of all values before each position. Any stretch is then the difference of two of them.

<figure data-figure="sums"></figure>

### Why nothing is missed

Take any subarray and its smallest value. That value's widest stretch covers the whole subarray, with the same smallest value and at least the same sum. So its product is at least as large, and we measured it.

Three slips break this:

- **Letting an equal value stop both sides.** On `nums = [5, 1, 4, 4]` each 4 would stand alone, and the code returns 25. The answer is 32. Two equal values measuring the same subarray does no harm, since we keep only the largest.
- **Stretching only to the left.** On `nums = [4, 5, 6]` the 4 never takes in the 5 and 6, and the code returns 36. The answer is 60.
- **Taking the remainder before comparing.** On `nums = [31000, 1, 32000]` the largest product is 32000 × 32000, whose remainder is only 23999993. The code returns 961000000, from the smaller product 31000 × 31000.

### Cost

In each walk, a position is pushed once and popped at most once. The prefix sums and the final pass take one step for each value. So this is O(n) time. The prefix sums, the limits and the stack take O(n) space.

In the tests, a product can reach about 8 × 10^18, which fits in 64 bits. Multiply in 64-bit integers in C++ and Java, and with `BigInt` in JavaScript.
