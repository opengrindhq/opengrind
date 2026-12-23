## Halve until it stops dividing evenly

Being even is not enough: 6 and 12 are even, but neither is a power of two. We need a test that a number like 12 can't slip past.

Every power of two above 1 is double a smaller power of two. So an even number is a power of two exactly when its half is too. That lets us swap `n` for `n / 2` without changing the answer, and keep going while `n` is even.

The halving stops at an odd number. The only odd power of two is 1, so the answer is yes when 1 is left, and no for anything else.

The picture below runs this on the first example, 8. Watch the row shrink to a single box.

<figure data-figure="halve-to-one"></figure>

The next picture runs the same code on 12, which stops at 3.

<figure data-figure="halve-stuck"></figure>

Zero needs care. It is even, and half of zero is zero, so the loop would never end. Return `false` for zero and negative numbers before the loop. The test `zero-input` catches a missing check.

The number halves on every pass, so this is O(log n) time. The longest run is 30 halvings, for `2^30`. It keeps only `n`, so it takes O(1) space.

## One set bit

The halving is quick already. But binary shows the answer without any loop.

Doubling a binary number moves every digit one place left and puts a 0 at the end. Doubling starts from 1, so a power of two always has a single 1. No doubling ever adds another. Every other positive number has at least two 1s, as the picture below shows.

<figure data-figure="in-binary"></figure>

So the question becomes: is the lowest 1 of `n` its only 1? Remove that 1 and see whether anything is left. Subtracting 1 does most of the work. The lowest 1 becomes 0, the 0s after it become 1s, and the digits before it stay the same.

Now AND `n` with `n - 1`, which keeps a 1 only where both numbers have one. The lowest 1 of `n` is gone, and nothing new appears after it. Only the 1s before it are left. If the result is 0, there were none.

The next picture shows it on 8, which is `1000`.

<figure data-figure="lone-one"></figure>

On 12, which is `1100`, watch the blue 1. It sits to the left of the lowest 1, so it survives.

<figure data-figure="second-one"></figure>

A 1 in binary is called a set bit, and testing bits like this is called bit manipulation.

### Why the sign check stays

Zero has no 1 at all, so `0 & (0 - 1)` is 0 and zero would pass. The smallest 32-bit integer, `-2^31`, is stored as a 1 followed by 31 zeros. Without the check it passes too in languages where 32-bit integers wrap around. The tests `zero-input` and `smallest-int` catch these.

If you write the test in one line, keep the parentheses: `(n & (n - 1)) == 0`. In C++, Java and JavaScript, `==` is applied before `&`.

### Cost

One comparison, one subtraction, one AND and one more comparison: O(1) time for any input, and O(1) space.
