## Multiply down from n

The multiplying is easy. What needs care is where it starts, what 0 gives, and how large the answer gets.

Start from the answer we want. 5! is 5 × 4 × 3 × 2 × 1, and everything after the first 5 is 4!. So the answer for `n` is `n` times the answer for one less.

A function can follow that rule by calling itself, which is called recursion. The call for `n` asks for the answer to `n - 1` and waits. When that answer comes back, the call multiplies it by `n`. The calls stop at 0, the base case, which returns 1.

The picture below runs this for `n = 3`. Blue calls are waiting. Watch them pile up first, then multiply from the bottom row to the top.

<figure data-figure="calls"></figure>

This is correct, because every number from `n` down to 1 gets one call and is multiplied in once.

The base case has to be 0, not 1. If the calls stop only at 1, a call for 0 goes on to -1, then -2, and never stops. The test `zero-factorial` catches this.

There are `n` multiplications, so this takes O(n) time. But no call can finish until the one under it does. At the deepest point `n + 1` calls are open in memory, which is O(n) space.

## Multiply up from 1

The calls wait because they start at `n`, the end that isn't ready yet. Start at 1 and nothing has to wait. Each number needs only the product of the numbers before it.

So keep one `product`. Start it at 1, then multiply it by 2, by 3, and so on up to `n`.

The picture below runs this for `n = 5`. Watch the blue numbers: the newest product is always all of them multiplied together.

<figure data-figure="loop"></figure>

This doesn't save multiplications in any way that matters. What it saves is the memory for the waiting calls.

### Why it's correct

After the pass for `i`, `product` is the answer for `i`. The next pass multiplies in `i + 1`, which makes it the answer for `i + 1`. The last pass multiplies in `n`, so the loop ends on `n!`.

For 0 and 1 the loop never runs, and `product` is still 1. That is the right answer for both. Starting `product` at 0 would break everything, since 0 times any number is 0.

### The answer gets large

The products grow fast. 12! is 479,001,600, which fits in a signed 32-bit integer. The largest value that type holds is 2,147,483,647, and 13! is above 6 billion.

The picture below keeps the product in 32 bits for `n = 13`. Each bar is the number of bits a product needs. Watch for the one that rises above the blue band.

<figure data-figure="too-small"></figure>

The wrong answer is dangerous because it looks like a normal number. The test `thirteen-overflows-int32` catches it. So the C++ code uses `long long` and the Java code uses `long`, which have 64 bits. Python integers grow as needed. JavaScript numbers are exact up to about 9 quadrillion, and 18! is about 6.4 quadrillion.

### Cost

The loop makes `n - 1` multiplications, so it takes O(n) time. It keeps one product and one counter, so it uses O(1) space.
