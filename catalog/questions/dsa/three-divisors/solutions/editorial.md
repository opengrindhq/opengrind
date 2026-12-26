## Count every divisor

Counting divisors is easy. What takes a closer look is what kind of number ends up with exactly three.

The direct way is to divide `n` by every number from 1 to `n`. Count the ones that leave nothing over, and compare the count with three. The picture below runs this on 9.

<figure data-figure="every-number"></figure>

No number is skipped, so the count is right. The cost is one test for each number up to `n`: O(n) time and O(1) space. At the limit that is 10,000 tests, which is still quick. But most of them find nothing, and there is a much shorter way.

## Look only at the root

Every divisor has a partner: the two multiply to `n`. So divisors come in twos, unless one is its own partner. The picture below joins the partners for three numbers. Watch which divisor is left alone.

<figure data-figure="pairs"></figure>

A count of three is odd, so one divisor must be its own partner. That divisor is the square root of `n`, and it must be a whole number. We call it the root.

1, the root and `n` are then three divisors already. Anything else that divides the root also divides `n`, and would be a fourth. So nothing between 1 and the root may divide it. In other words, `n` must be the square of a prime.

This gives two short checks.

### Check 1: is there a whole root?

Raise `root` while the next square still fits in `n`. If `root × root` isn't `n`, return `false`. The picture below shows this on 12.

<figure data-figure="no-root"></figure>

### Check 2: does anything divide the root?

Divide the root by each number from 2 up to `root - 1`. The picture below does this for 25, whose root is 5.

<figure data-figure="prime-root"></figure>

### Why it's correct

If a number between 1 and the root divides the root, it divides `n` too, so there are at least four divisors. If none does and the root is at least 2, the root is prime, and `n` is that prime times itself. Its divisors can use the prime zero, one or two times. That makes exactly three.

### The traps

**Accepting every whole root.** The picture below shows the whole code on 36. The first check passes, and only the second finds the problem.

<figure data-figure="divided-root"></figure>

**Accepting 1.** Its root is 1, so 1, the root and `n` are all the same number. It has one divisor, not three. The code returns `false` when the root is below 2.

**Counting only up to the root.** For 9 this finds 1 and 3, and misses 9, the partner of 1. The count is 2, so the answer comes out wrong.

### Cost

Finding the root takes about √n steps, and testing it takes at most as many again. That is O(√n) time and O(1) space. For 10,000 the root is 100, so there are never more than about 200 steps, instead of 10,000.
