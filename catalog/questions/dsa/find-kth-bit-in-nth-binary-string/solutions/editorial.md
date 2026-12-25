## Build the whole string

The rule tells us how to write a whole string, but we want one bit of it. The simplest way is to write every string up to `Tn`, then read position `k`.

The picture below does this for the third example, `n = 4` and `k = 10`. Each new string has three parts: a left half, a middle and a right half.

<figure data-figure="build"></figure>

This is correct, but each string is about twice as long as the one before. `T20` has 1,048,575 bits, and we want one. That is O(2^n) time and O(2^n) space. It still runs for `n = 20`, but every extra round doubles the work.

## Walk down one round at a time

Look at where the three parts of `Tn` come from:

- **The left half** is a plain copy of `T(n-1)`. Position `k` holds the same bit in both.
- **The middle**, position `2^(n-1)`, is always 1.
- **The right half** is the left half backwards and flipped. So each bit there has a partner in the left half, as far before the middle as it is past it. The partner holds the opposite bit.

**So every bit is known, or comes from one bit of a shorter string.** We can follow that single bit down and never write the rest.

The partner of `k` is at `2^n - k`, which is twice the middle minus `k`. On the way down we don't know any bit yet. But we can remember whether the answer is the bit where we stand or its opposite. The code keeps this in `flipped`, and each move to a partner toggles it.

The picture below follows the same position. Watch how a partner sits across the middle.

<figure data-figure="walk-to-middle"></figure>

That walk stopped at a middle. If none is met, it goes all the way to `T1`, which is 0. The picture below shows that, and a step from a left half, which flips nothing.

<figure data-figure="walk-to-first"></figure>

### Why it's correct

At every step, the answer is the bit where we stand, or its opposite if `flipped` is true. At the start we stand on the answer itself. A step down from the left half changes nothing. A move to a partner swaps same and opposite. Each round makes the string shorter, so we always end at a middle or at `T1`, where the bit is known.

### Two ways to get the right half wrong

You may read the right half forwards, and use `k - middle`. The picture below runs that on `n = 4` and `k = 9`.

<figure data-figure="forward"></figure>

Or you may find the partner and forget the flip. `T2` is `011`. For `n = 2` and `k = 3`, the partner is position 1, which holds 0. Without the flip we return 0, but the answer is 1.

### Cost

Each step does a few sums and drops one round, so there are at most `n - 1` steps, 19 at most here. That is O(n) time. We keep only `n`, `k`, the middle and `flipped`, so it is O(1) space.
