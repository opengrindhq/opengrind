## Try starting numbers one at a time

Three consecutive integers are fixed by the first one. We don't know that first number, but we can try them in order.

Start with -1, 0, 1, which add up to 0. Since `num` is never negative, nothing smaller can work. Slide one place right each time. Return the three numbers when their sum is `num`.

The picture below runs this on `num = 21`. Watch the sums underneath: each is 3 more than the last.

<figure data-figure="scan"></figure>

If the sum passes `num` without matching it, no answer exists, because later sums are even bigger. For `num = 10`, the sums go 0, 3, 6, 9, 12. They jump over 10, so the answer is an empty list.

This is correct, but slow. The sum grows by only 3 per try, so it takes about `num / 3` tries. That is O(num) time and O(1) space. For `num` near 10^15, that is over 300 trillion tries.

## Divide by 3 to get the middle

Every sum above was a multiple of 3. The picture below shows why, with 6, 7 and 8 drawn as rows of blocks.

<figure data-figure="level"></figure>

The first number is 1 below the middle, and the last is 1 above it. The two differences cancel. So the sum of three consecutive integers is always three times the middle one.

In algebra, call the middle number `m`. Then `(m - 1) + m + (m + 1) = 3m`. This holds for zero and negative numbers too.

Now work backwards from `num`. Divide it by 3 to get the middle number, then step 1 down and 1 up for the other two. The picture below does this for 21.

<figure data-figure="divide"></figure>

### When there is no answer

The sum is always a multiple of 3. So if dividing `num` by 3 leaves a remainder, no triple exists. The picture below tries 10.

<figure data-figure="left-over"></figure>

Skipping this check is the usual mistake. For `num = 4`, dividing and rounding down gives a middle of 1. That returns `[0, 1, 2]`, which adds up to 3, not 4.

### Why nothing is missed

Any valid triple must have `num / 3` as its middle number. So there is only one candidate, and its sum is exactly `num`. When `num` is 0, the middle is 0 and the answer is `[-1, 0, 1]`.

### Cost

One remainder, one division and two small sums take the same time for any `num`. So this is O(1) time and O(1) space. In C++ and Java, use a 64-bit integer, because 10^15 doesn't fit in 32 bits.
