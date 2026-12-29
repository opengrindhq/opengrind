## Test each candidate with trial division

A pair has two unknown numbers, `x` and `y`. But they must add up to `n`, so once we choose `x`, the other is fixed: `y = n - x`. We only need to try each `x`.

We can also stop `x` at half of `n`. Past the middle, 13 + 7 is only 7 + 13 again with the numbers swapped.

So there are about `n / 2` splits, and each one asks the same question twice: is this number prime? The simplest test divides the number by 2, then 3, and so on. If one of them divides it evenly, it isn't prime.

The test can stop at the square root. If a number splits into two factors, the smaller one is at most its square root.

The picture below tests every split of the first example. Watch the divisors: 2 turns up again and again.

<figure data-figure="one-by-one"></figure>

It is correct, because every split gets a full test. But each test starts again from 2. A prime near a million takes almost 1,000 divisions, and there are tens of thousands of primes to test. That is O(n × √n) time and O(1) extra space. At the largest `n` it is tens of times slower than the approach below.

## Sieve once, then scan

The test of 4 finds that 2 divides it. The tests of 6, 8, 10 and 18 find the same thing, each on its own. One fact, "2 is prime", could have settled them all.

So turn the work round. Don't ask each number for its divisors. Let each prime strike out its own multiples, once, before we look at any pair.

Keep one flag for each number up to `n`. All start as prime, except 0 and 1. Walk up from 2. A number that is still standing is prime, so strike out its multiples.

<figure data-figure="strike-out"></figure>

This is called the Sieve of Eratosthenes. Now every number's answer is one lookup away. Go through the same splits as before and keep those where both flags still say prime. In the picture below, that means a column that is green twice.

<figure data-figure="look-up"></figure>

`x` goes up from 2, so the pairs come out in the order the question asks for.

### Why it's correct

Only a multiple of a smaller prime is struck out, so no prime is lost. And a number that isn't prime has a prime factor no larger than its square root. That prime strikes it out.

A multiple of `p` between `p` and `p × p` has a smaller prime factor, so it is already gone. That is why striking starts at `p × p`, and why it ends once `p × p` is more than `n`.

### Where it goes wrong

**Leaving 1 as a prime.** No prime strikes out 1, so its flag must be cleared by hand. If `x` starts at 1 and the flag is still set, `n = 8` gives 1 and 7 as well as 3 and 5.

**Stopping before the middle.** The two primes may be equal. For `n = 6` the answer is 3 and 3. A scan that needs `x < y` returns nothing.

### Cost

A prime `p` strikes out at most `n / p` numbers. Added up over all the primes, that is O(n log log n) time. The log of a log grows so slowly that this is close to a single pass. The scan adds `n / 2` steps of two lookups each. The flags take O(n) space.
