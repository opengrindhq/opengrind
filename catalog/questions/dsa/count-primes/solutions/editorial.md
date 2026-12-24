## Test each number by trial division

There is no simple formula for how many primes lie below `n`. We have to find out which numbers are prime.

The simplest way is to test each number `k` on its own. Divide it by 2, then 3, and so on. If one of them divides `k` evenly, `k` is not prime.

We can stop at the square root of `k`. If `k` splits into two factors, the smaller one is at most the root. So a number with no divisor up to there has none at all.

The picture below tests every number below 10. Watch the divisors under the row: 2 is tried again for every number from 4 up.

<figure data-figure="one-by-one"></figure>

It is correct, because every number gets a full test. But a prime near five million needs over 2,000 divisions, and there are hundreds of thousands of primes. That is O(n × √n) time and O(1) space, which is too slow.

## Sieve of Eratosthenes

Each test starts from nothing. Yet once we know that 2 is prime, we know that 4, 6, 8 and every later even number is not. We can strike them all out without one division.

So turn the question round. Don't ask each number for its divisors. Let each prime strike out its multiples, and count what is left.

Keep one flag for each number below `n`. All start as prime, except 0 and 1. Walk up from 2. If a number is still standing, it is prime, so strike out its multiples.

The picture below runs this on the first example. Watch where 3 starts, and how few new strikes it makes.

<figure data-figure="strike-out"></figure>

This is called the Sieve of Eratosthenes.

### Why it's correct

Only a multiple of a smaller prime is ever struck out, so no prime is lost. And every number that isn't prime has a prime factor no larger than its square root. That prime strikes it out.

This also tells us where to start and stop. A multiple of `i` between `i` and `i × i` has a smaller prime factor, so it is already gone. Start at `i × i`. Once `i × i` reaches `n`, there is nothing left to strike.

The Python code ends its walk there and then counts the flags. The other three keep walking to `n - 1` and count as they go. Past the root they strike out nothing, so the answer is the same.

### Where it goes wrong

**Stopping one short of the root.** The root of 122 rounds down to 11, and 11 must still take its turn. If it doesn't, 121 = 11 × 11 stays standing. The count comes to 31, but the answer is 30.

**Counting `n` itself.** For `n = 7` the primes below it are 2, 3 and 5, so the answer is 3. A row of flags that includes 7 gives 4.

### Cost

A prime `p` strikes out at most `n / p` numbers. Added up over all the primes, that is O(n log log n) time. The log of a log grows so slowly that this is close to a single pass. The flags take O(n) space.
