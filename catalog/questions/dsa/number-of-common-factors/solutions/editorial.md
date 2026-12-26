## Test every number that could divide both

We don't know which numbers divide both `a` and `b`, but testing one number is easy. Divide `a` by it, divide `b` by it, and look at the remainders.

The direct way is to test every number from 1 up to the larger of the two. For 2 and 1000 that is 1000 numbers, and nearly all of them are hopeless. A number above 2 can't divide 2.

That gives us a place to stop. A factor of a number is never larger than the number itself. So a common factor is never larger than the smaller of `a` and `b`, and testing can end there. For 2 and 1000 that is two numbers, not 1000. When `a` and `b` are equal, it saves nothing.

The picture below runs this on 8 and 20. Watch the first two rows: a number is counted only when it is blue in both.

<figure data-figure="check-both"></figure>

Three numbers are blue in both rows, 1, 2 and 4, so the answer is 3.

### Why nothing is missed

Every number from 1 to the smaller of `a` and `b` gets both tests. Every number above that fails to divide the smaller one, so it can't be a common factor. The count is therefore exact.

Two slips break this. The first is to test only `a`. The picture below does that on 10 and 3.

<figure data-figure="one-number"></figure>

The loop counts 2 as well as 1, so it returns 2. The answer is 1.

The second slip is to end the loop one number early. The smaller number can itself be a common factor. That happens whenever it divides the larger one, as 7 divides 21.

<figure data-figure="stop-short"></figure>

The loop must include the smaller number. This also covers the smallest input: for 1 and 1 it tests 1 and returns 1.

### Cost

Each number takes two divisions. The loop runs once for each number up to the smaller of `a` and `b`, which is O(min(a, b)) time. Here that is at most 1000 passes, so it is quick. Only a few numbers are stored, which is O(1) space.

For much larger numbers there is a faster way. Every common factor divides the greatest common divisor, the largest number that divides both, and every factor of it is common. For 45 and 30 that is 15, and the factors of 15 are 1, 3, 5 and 15. So we could find that one number and count only its factors. At these limits the plain loop is enough.
