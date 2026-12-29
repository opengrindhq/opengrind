## Check every ordering

The rule is easy to test on one ordering. The hard part is that there are so many orderings.

The simplest way is to write out every ordering of the numbers 1 to `n` and test each one. Go through its positions from left to right. If a prime sits at a position that isn't prime, the ordering doesn't count.

The picture below does this for `n = 3`. Watch which rows get crossed out, and where the crossed number sits.

<figure data-figure="every-ordering"></figure>

Nothing is missed, because every ordering is tested. But `n` numbers have `n!` orderings, which is `n × (n - 1) × ... × 1`. For `n = 10` that is about 3.6 million. For `n = 100` it has 158 digits, so no computer could finish.

Each test looks at `n` positions and may try divisors up to the square root of `n`. So the time is O(n! × n √n), with O(n) space for the ordering.

## Count the primes, then multiply two factorials

Look at the rows that counted. The number 1 never moved, and only 2 and 3 changed places. We can count such orderings without writing them out.

The positions carry the same numbers as the row itself, 1 to `n`. So there are exactly as many prime positions as prime numbers. Each prime needs a prime position, so the primes fill all of them. The other numbers get the positions that are left.

The picture below shows this for `n = 7`. To test a number, we look for a divisor from 2 up to its square root. Watch the two rows: they always gain the same color together.

<figure data-figure="two-groups"></figure>

So the count doesn't depend on which numbers are in a group, only on how many are in each group. With 4 primes, the first prime position has 4 choices, the next has 3, then 2, then 1. That product is `4!`, the factorial of 4. The 3 other numbers have `3!` orderings in the same way.

Any ordering of the primes goes with any ordering of the others, so we multiply the two counts. The picture below builds the product one position at a time. It goes from the last position to the first, in the same order as the loop.

<figure data-figure="choices"></figure>

### Two mistakes to avoid

The number 1 is not prime. If it is counted as one, `n = 2` gives 2 instead of 1.

The product also gets too big for a normal integer. At `n = 20` it is `8! × 12!`, about 19 trillion, far past a 32-bit integer. From `n = 26` it no longer fits in 64 bits. So take the remainder after every multiplication. That is safe, because a remainder taken early doesn't change the final remainder of a product.

### Cost

Testing one number tries at most `√n` divisors, and there are `n` numbers. The two products take `n` multiplications together. So the time is O(n √n). Only a few counts are kept, so the space is O(1).
