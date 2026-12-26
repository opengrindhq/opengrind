## Exclusive-or swap

Two variables hold two values, and there is nowhere to put a third. So the first assignment is already a problem. The picture below tries two plain copies on the third example, 10 and 6. Watch the blue value.

<figure data-figure="copy-loses"></figure>

After `x = y`, both variables hold 6 and the 10 is gone. A spare variable would have kept it, but we don't have one. So the first step must put something in `x` that loses neither value.

What works is the difference between the two. If you know one value and exactly how the other differs from it, you can work out the other.

In binary, "how they differ" is easy to write down. Put a 1 in each column where the two digits differ, and a 0 where they match. The operator that does this is exclusive-or, written `^` and called XOR for short.

XOR also undoes itself. A 1 flips the digit it meets, and a 0 leaves it alone. So XOR with the difference turns either value into the other.

That gives three steps:

1. `x ^= y` puts the difference in `x`.
2. `y ^= x` flips the old `y` where the two differ. `y` is now the old `x`.
3. `x ^= y` combines the difference with the old `x`. `x` is now the old `y`.

The picture below runs them on the same pair. Each step adds one row, the XOR of the two rows just above it. Watch the blue and green rows change names.

<figure data-figure="three-steps"></figure>

Then return `[x, y]` as they now stand: `[6, 10]`.

### Why it always works

Each column is handled on its own, and there are only two cases. If the digits match, the difference is 0, so nothing flips and both stay as they are. If they differ, the difference is 1, and flipping either digit gives the other one.

Nothing here depends on the size or the sign. A negative number is stored as a row of bits too, and its sign bit is one more column. Equal values are fine as well: `x` becomes 0 in between, which means "no difference".

### Other ways without a spare variable

**Multiply, then divide.** Set `x` to the product and divide the values back out. One zero makes the product 0, and the other value is lost. On the test `zero-first`, 0 and 9, the last step divides by zero. The product of two large values, up to 10^18, also doesn't fit in 32 bits.

**Add, then subtract.** `x = x + y`, `y = x - y`, `x = x - y` is correct here, since a sum is at most 2 billion and fits in 32 bits. For values near the 32-bit limits the sum can overflow, which C++ doesn't define for signed integers. XOR never needs more bits than its inputs.

In everyday code, use a spare variable or your language's own swap. They are easier to read and just as fast.

### Cost

Three operations, whatever the values: O(1) time. Nothing is stored beyond `x` and `y`, so it takes O(1) extra space.
