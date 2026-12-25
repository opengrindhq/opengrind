## Test each number

A range can hold a billion numbers, and special ones are rare. The hard part is finding them without looking at every number.

Start with the plain way. Count all the divisors of each number `x`, including `x` itself. A special number has two proper divisors, so it has exactly three divisors in all.

Divisors come in pairs that multiply to `x`. In each pair, the smaller one is at most the square root of `x`. So trying `d` up to that root finds every pair.

The picture below runs this on the third example. Watch the last step, where a divisor pairs with itself.

<figure data-figure="one-by-one"></figure>

This is correct, but slow. A number near a billion needs about 31,600 tries, and the range can hold a billion numbers. That is O((r - l + 1) × √r) time and O(1) space.

## Find the primes up to the root

Which numbers have exactly three divisors? The picture below shows the pairs of three numbers, one at a time.

<figure data-figure="pairs"></figure>

A count of three is odd, so one divisor must pair with itself. That makes `x` a square, `p × p`. If any number between 1 and `p` divides `p`, it divides `x` too, and the count goes past three. So `p` must be prime. And every prime works: the only divisors of `p × p` are then 1, `p` and `p × p`. Special numbers are exactly the squares of primes.

Now turn the question round. Don't test the range. List the primes `p` with `p × p` at most `r`, which means `p` is at most √r. Even for a billion, that root is only 31,622.

To find these primes, keep one flag for each number up to the root. Walk up from 2. A number still standing is prime, so strike out its multiples. This is called the Sieve of Eratosthenes.

Then check each prime's square against `l`. The picture below does this for 14 to 40. Watch 4 and 5. Both squares are in the range, but only one counts.

<figure data-figure="roots"></figure>

The answer is the size of the range minus the special numbers in it.

### Why it's correct

Only multiples of a smaller prime are struck out, so no prime is lost. A number that isn't prime has a prime divisor no larger than its own square root, and that prime strikes it out. A multiple of `p` between `p` and `p × p` has a smaller prime divisor, so it is already gone.

Each prime gives one square, and different primes give different squares. So each special number is counted once. The walk ends at the root of `r`, so no square is past `r`.

### Where it goes wrong

**Counting every square.** From 14 to 40 the squares are 16, 25 and 36. Subtracting all three from 27 gives 24, but the answer is 26. The number 1 is a square too, and it has no proper divisors at all.

**Leaving out the top.** From 2 to 49, the number 49 = 7 × 7 is special and equals `r`. Code that stops while `p × p` is below `r` misses it and returns 45. The answer is 44.

### Cost

Striking out takes O(√r × log log r) time. The log of a log grows so slowly that this is close to a single pass over the flags. The last walk adds √r steps. The flags take O(√r) space.

The size of the range no longer matters: a billion numbers cost about as much as one number near a billion.
