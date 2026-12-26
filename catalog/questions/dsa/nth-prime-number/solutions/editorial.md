## Test each number by trial division

No simple formula gives the nth prime. We have to find the primes in order and count them.

The simplest way is to test each number `k`, from 2 up. Divide it by 2, then 3, and so on. If one of them divides `k` evenly, `k` is not prime.

We can stop at the square root of `k`. If `k` splits into two factors, the smaller one is at most the root. So a number with no divisor up to there is prime. Count it, and return the nth one.

The picture below finds the 6th prime. Watch the divisors under the row: 2 is tried again for every number from 4 up.

<figure data-figure="one-by-one"></figure>

This is correct, because no number is skipped and each gets a full test. The cost grows with the answer. For `n = 10,000` the walk goes up to 104,729 and makes about 2.9 million divisions. If the answer is M, that is at most O(M × √M) time, with O(1) space.

## Cross out the multiples of each prime

Each test starts from nothing. Yet once we know that 2 is prime, we know that 4, 6, 8 and every later even number is not. We can cross them all out without one division.

So take a range that is sure to hold the answer, and walk up from 2. A number that is still standing is prime. Add it to a list, and cross out its multiples. The answer is then place `n` in the list. The code counts places from 0, so that is `primes[n - 1]`.

The picture below does this for the 6th prime, on a small range. Watch where each prime starts crossing out, and how few new numbers it finds.

<figure data-figure="cross-out"></figure>

This is called the Sieve of Eratosthenes.

### Why it's correct

Only a multiple of a smaller prime is crossed out, so no prime is lost. Every number that isn't prime has a prime factor no larger than its square root. That prime crosses it out before the walk gets there.

It also tells us where a prime `i` can start. A multiple below `i × i` has a smaller prime factor, so it is already gone.

### How far to go

We must choose the range before we know the answer. Ten times `n` looks like plenty, but it is a trap. The picture below shows where it breaks.

<figure data-figure="range"></figure>

The code goes up to 110,000 for every `n`, because the 10,000th prime is 104,729. If you don't know that number, use a formula. From `n = 6` on, the nth prime is below `n × (ln n + ln ln n)`, where `ln` is the natural logarithm. For `n = 10,000` that gives about 114,307.

### Cost

With a range of M numbers, a prime `p` crosses out at most `M / p` of them. Added up over the primes, that is O(M log log M) time, close to a single pass. The range and the list take O(M) space.

Here that is about 213,000 crossings, against 2.9 million divisions for the largest `n`. For a small `n` the first way does less work, because this one always walks the whole range. Both pass within the limits. Crossing out wins when `n` is large, or when you keep the list to answer many calls.
