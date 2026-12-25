## Test each number by trial division

A range hides its primes. No simple formula lists them, so we have to find out which numbers are prime.

The simplest way is to test each number on its own. Divide it by 2, then by 3, and so on. If a division leaves nothing over, the number is not prime.

We can stop at the square root. If a number splits into two factors, the smaller one is at most the root. So a number of 2 or more with no divisor up to there is prime. The number 1 is not prime.

The picture below tests the numbers from 8 to 13. Watch the ÷ 2 row: every number pays for that division again.

<figure data-figure="one-by-one"></figure>

Now we know the primes. Which pairs should we measure? The next picture takes two primes with a third between them.

<figure data-figure="prime-between"></figure>

The outer gap is the two inner gaps added together, so it is always wider than either. The closest pair must be neighbours. So one walk that remembers the previous prime measures every pair that matters. Here it is on the first example.

<figure data-figure="scan"></figure>

If the range holds no prime, or only one, no gap is ever measured. The answer stays `[-1, -1]`.

This is correct but slow. A prime near a million needs almost 1,000 divisions, and the range can hold a million numbers. That is O((right - left) × √right) time. The space is O(1).

### When two gaps are equal

The question wants the smallest first prime. The walk meets smaller primes first, so the first pair with the smallest gap must stay. Replace the best only when the new gap is strictly smaller. The picture below shows the range from 100 to 140, where three pairs share the smallest gap.

<figure data-figure="ties"></figure>

## Find all the primes together, then walk them

The walk is already cheap. The slow part is the testing, because each test starts from nothing. Yet once we know that 2 is prime, we know that 4, 6, 8 and every later even number is not. We can strike them all out without a division.

So keep one flag for each number up to `right`, and go up from 2. If a number `p` is still standing, it is prime, so strike out its multiples. The picture below does this for 8 to 13 again.

<figure data-figure="strike-out"></figure>

This is called the Sieve of Eratosthenes. Then the same walk over neighbouring primes gives the answer.

### Why it's correct

Only a multiple of a smaller prime is ever struck out, so no prime is lost. And every number of 4 or more that isn't prime has a prime factor no larger than its square root. The flags of 0 and 1 are cleared at the start. That prime strikes it out, so we can stop once `p × p` is past `right`.

### Where it goes wrong

The range includes `right`, so the flags must too. For 8 to 13 the answer is 11 and 13. If the flags end at 12, only 11 is found and the answer comes out as `[-1, -1]`.

### Cost

A prime `p` strikes out at most `right / p` numbers. Added up over all the primes, that is O(right × log log right) time. The log of a log grows so slowly that this is close to a single pass. The walk adds at most `right` steps.

The flags take O(right) space. That is the price of testing no number on its own.
