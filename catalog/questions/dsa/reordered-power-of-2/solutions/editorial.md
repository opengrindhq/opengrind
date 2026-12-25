## Try every order of the digits

A power of two may be hiding in the digits of `n`, but the digits don't say which order brings it out.

The direct way is to try them all. Build each order of the digits, skip it if it starts with zero, and ask whether the number is a power of two.

Binary makes that question quick. A power of two has a single 1 in binary, and every other positive number has at least two. The expression `value & (value - 1)` takes away the lowest 1. If nothing is left, that 1 was the only one.

The picture below runs this on 812. All six orders are there, each beside its binary form. The search ends at the first one with a single 1.

<figure data-figure="orders"></figure>

The zero rule needs its own check. The next picture leaves that check out, on `n = 20`.

<figure data-figure="leading-zero"></figure>

With `d` digits there are up to `d!` orders, and building each one takes `d` steps. That is O(d! × d) time and O(d) space. Nine digits already have 362,880 orders. When the answer is false, every one of them is tried.

## Compare digit counts with each power of two

Turn the search around. The orders of `n` are many, but the powers of two are few. Only 34 of them have ten digits or fewer. So take each power and ask whether `n` can be reordered into it.

For that, we need something about a number that reordering can't change. The order changes, but the digits don't. Keep ten boxes, one for each digit, and count how many times each digit appears. For 812, the boxes for 1, 2 and 8 hold one each, and the rest hold zero. Write it as 128 or 281, and the boxes stay the same.

Two numbers can be reordered into each other exactly when all ten boxes agree. This is called comparing digit counts.

So count the digits of `n` once. Then go through `1, 2, 4, 8, ...`, count each power's digits, and compare. In the picture below, watch the red boxes. One red box is enough to rule a power out.

<figure data-figure="compare-powers"></figure>

### Why it's correct

If the boxes agree, the power uses exactly the digits of `n`, so it is one of the orders. If a box differs, no order can fix it, because reordering never changes a count. The zero rule takes care of itself: a power of two is never written with a zero in front.

### How far to go

Don't stop at `n`. An order can be bigger than the number you started with: 46 becomes 64. A loop that ends once the power passes `n` stops at 32 and wrongly returns false.

A match must have as many digits as `n`, and `n` has at most ten. The last power with ten digits is 2^33, so any limit from there up is safe. The code tries forty powers, up to 2^39. In C++ and Java these need a 64-bit integer.

### Cost

There are at most forty powers, each with at most twelve digits, and ten boxes to compare. None of that grows with `n` inside its limits, so this is O(1) time. The boxes for two numbers take O(1) space.
