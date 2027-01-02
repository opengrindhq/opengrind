## Toggle with a mask of k ones

Each of the rightmost `k` bits must become its opposite. Some are 0 and some are 1, so they don't all change the same way.

Start with one bit at a time. Each position is worth a power of two: 1, 2, 4, 8 and so on. Visit the rightmost `k` positions. If the bit there is 0, add what the position is worth. If it is 1, subtract it.

That is right, and it takes one pass for each bit, so up to 31 passes. Each pass also has to check which bit is there.

One operation can toggle them all, without checking any. XOR compares two numbers position by position. It writes 1 where the two bits differ and 0 where they match. So XOR with 1 toggles a bit, and XOR with 0 keeps it.

Now we need a number with a 1 in each of the rightmost `k` positions and a 0 everywhere else. Such a number is called a mask, because its ones pick the bits to work on.

To build it, shift a single 1 left by `k` positions. It now stands just left of the bits we want. Take one away, and that 1 becomes 0 while every 0 to its right becomes 1.

The picture below does this for `n = 10` and `k = 3`. Watch how the blue positions of `mask` line up with the bits that must toggle.

<figure data-figure="toggle-all"></figure>

### Why it's correct

Every position meets either a 1 or a 0 in `mask`. The rightmost `k` meet a 1, so each bit there toggles, whichever it was. All the others meet a 0, so they stay. XOR carries nothing from one position to the next, so no toggle disturbs another bit.

If `n` is made of exactly `k` ones, they all become 0. The second example shows it: 7 with `k = 3` gives 0.

### The zeros above the top bit

It is tempting to stop at the top bit of `n`, its leftmost 1. But the zeros to its left count too, and `k` can reach them. The test `clamp-trap` has `n = 5` and `k = 8`. The picture below cuts `k` down to the 3 bits that 5 is written with.

<figure data-figure="left-out"></figure>

Working on the binary text of `n` fails in the same way, unless you first add zeros in front.

### Two slips in the code

Keep the brackets in `(1 << k) - 1`. Without them, all four languages here do the subtraction first, so `1 << k - 1` is a single 1.

With `k = 31`, the shifted 1 is 2 to the power 31, one more than a signed 32-bit integer can hold. C++ and Java build it in 64 bits. JavaScript shifts in 32 bits, so its code writes `2 ** k` instead. The answer itself always fits.

### Cost

There is one shift (or one power in JavaScript), one subtraction and one XOR, whatever `k` is. That is O(1) time and O(1) space. The pass for each bit is O(k) time. With `k` at most 31 the saving is small, but the code is also shorter and has no branch.
