## Factor each number

A number may be divisible by the same prime many times. We have to count its *different* primes, and do it for every number up to `n`.

The simplest way takes one number `k` at a time. Try the divisors 2, 3, 4 and so on. When one goes in, write it down once, then divide it out as often as it goes. This way only primes ever get written down: by the time we try 4, every 2 is gone.

We can stop early. Once the next divisor times itself is more than what is left, no smaller divisor can go into it. So if more than 1 is left, it is one more prime. For 10, we divide by 2 and 5 is left. That 5 is the second prime.

The picture below does this for every number up to 12. Each step fills one column. Watch 4, 8 and 12: 2 goes in more than once, but it fills one cell.

<figure data-figure="one-by-one"></figure>

It is correct, because every number is fully factored. For `n = 500` it is fast enough. But a prime `k` needs divisors up to its square root, so the time is O(n × √n). The list of primes holds at most log₂ `k` entries, so the space is O(log n).

Most of that work finds nothing. To learn that 101 is prime, we try every divisor from 2 to 10, and none goes in.

## Count distinct primes with a sieve

We know where the blue cells of a row will be before we look. The multiples of 3 are 3, 6, 9, 12: every third number. So fill the same grid by rows, one prime at a time.

The blue cells themselves don't need storing. Keep one count for each number, all starting at 0. Each prime adds 1 to the count of every multiple of it, itself included. In the end, a number's count is how many different primes divide it.

We don't need a list of primes either. Walk up from 2. If a number's count is still 0 when we reach it, no smaller prime divides it, so it is prime.

The picture below runs this on the same numbers. Watch the counts: a number that already has one is skipped.

<figure data-figure="by-prime"></figure>

Letting each prime walk over its multiples is the Sieve of Eratosthenes. The usual one only marks numbers as not prime. This one counts.

### Why it's correct

Each prime visits each of its multiples exactly once. So 2 adds 1 to the count of 8, not 3, though 8 = 2 × 2 × 2. Every prime that divides a number is no larger than the number, so it has had its turn by the end.

A count can pass 2. 30 = 2 × 3 × 5 ends at 3, so test for exactly 2, not at least 2. For `n = 30`, "at least 2" returns 13, but the answer is 12.

### Where it goes wrong

**Starting at the square.** When we only list primes, prime `p` can start at `p × p`, since smaller primes have already marked the earlier multiples. Here 3 must add to 6 as well, or 6 stays at 1. For `n = 7` that mistake returns 0, but the answer is 1.

**Counting a prime each time it divides.** Then 4 = 2 × 2 and 9 = 3 × 3 get in. For `n = 9` that returns 3, but the answer is 1.

### Cost

A prime `p` has about `n / p` multiples up to `n`. Added up over all the primes, that is O(n log log n) time, close to a single pass. The counts take O(n) space.
