## Try every divisor of the smallest value

Finding the smallest and the largest value takes one pass over the list. The other values don't matter after that. The harder part is finding the largest number that divides both.

It can't be larger than the smallest value, because it has to divide that value. So start there and count down. The first number that divides both is the greatest common divisor, or gcd: every larger number has already failed.

The picture below runs this on `[5, 7, 11]`. A number divides a value when pieces of that length fill its row exactly.

<figure data-figure="count-down"></figure>

The count always stops, because 1 divides everything. When all the values are equal, the first number tried is the answer.

The time is O(n + min): one pass over n values, then at most one try for each number up to the smallest value. The space is O(1). With 999 and 1000, all the numbers from 999 down to 1 are tried. That is fine for these limits, but slow for values in the billions.

## Shrink the pair until one value is 0

Each failed try above tells us only that one number is wrong. We can do better by making the values themselves smaller, without changing the answer.

Lay pieces as long as one value along the other. The part left over is called the remainder. Keep the piece and the remainder as the new pair, and do it again. Watch the orange cells in the picture below: they are the next row b.

<figure data-figure="shrink"></figure>

The code calls the pair `a` and `b`. When `b` is 0, the answer is `a`. The first round may only swap the two, so it doesn't matter which one starts as the larger.

### Why the answer never changes

Suppose a number divides both 11 and 5. Take two 5s out of 11, and it must still divide the 1 that is left. It works the other way too: a number that divides 5 and 1 also divides 5 + 5 + 1, which is 11.

So the old pair and the new pair have exactly the same common divisors, and the same greatest one. At the end, the piece fills the row with nothing left over. That piece divides both values, and no larger number can divide the piece itself.

This is the Euclidean algorithm, also called the Euclidean method.

### The slips to avoid

It is tempting to take the gcd of the whole list. The picture below does that on `[6, 12, 9]`.

<figure data-figure="every-value"></figure>

It returns 3, but the answer is 6. A value in the middle of the range has no say.

Another slip is to use the first and the last value, as if the list were sorted. On `[4, 9, 2, 6]` that takes 4 and 6 and returns 2. The smallest is 2 and the largest is 9, so the answer is 1.

### Cost

After the swap, `a` is the larger value, and the remainder is less than half of it. If the piece is at most half of `a`, the remainder is smaller than the piece. If the piece is more than half, it fits once and leaves less than half.

So the pair shrinks fast: no pair within these limits needs more than 15 rounds. The time is O(n + log(max)), and for a long list the pass is the larger part. The space is O(1).
