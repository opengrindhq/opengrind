## Try every gap

There are two unknowns, and nothing says where to look. Trying values of `x` finds some pairs, but gives no clear place to stop.

One fact helps. `1/x` is smaller than `1/n`, so `x` is larger than `n`, and so is `y`. Call the two amounts past `n` the gaps: `d = x - n` and `partner = y - n`.

The picture below draws one pair as a rectangle. Watch the corner that the two strips miss.

<figure data-figure="rectangle"></figure>

So the two gaps always multiply to `n × n`. It works backwards too: any two positive numbers with that product give a pair. Each divisor of `n × n` is therefore one `d`, with exactly one partner, and gives one pair. Counting pairs means counting divisors.

The direct way is to test every number from 1 to `n × n`. The picture below runs this for `n = 6`.

<figure data-figure="every-gap"></figure>

No number is skipped, so no pair is missed. But the largest `n` needs 100 million tests, and nearly all of them find nothing. That is O(n²) time and O(1) space.

## Factor n once

We need how many divisors there are, not what they are. Primes give that number directly.

The picture below builds the divisors of 144 for `n = 12`.

<figure data-figure="choices"></figure>

Say a prime appears `e` times in `n`. The number `e` is its exponent. Squaring doubles it, so a divisor takes from 0 to `2 × e` copies of that prime. That is `2 × e + 1` choices. Choices for different primes don't affect each other, so multiply them.

To find each `e`, divide `n` by 2 as often as it goes, then by 3, and so on. This is trial division. The next picture runs it on 12.

<figure data-figure="factor"></figure>

### Why it can stop early

The loop runs while `p × p` is at most what is left of `n`. Every prime below `p` has already been divided out. So a left-over number with two prime factors would be at least `p × p`. Once `p × p` is larger, what is left is 1 or a single prime. A single prime has `e = 1`, so it gives 3 choices.

Three near-misses break a part of this:

- **Stopping when `p × p` equals what is left.** For 9 that takes 3 × 3 for one prime. The last picture shows it.
- **Forgetting the prime left over.** For 7 the loop divides nothing, so the count stays 1. The answer is 3.
- **Not doubling `e`.** For 2 that counts the divisors of 2, not of 4. It gives 2, and the answer is 3.

<figure data-figure="strict-bound"></figure>

For `n = 1` the loop never runs and nothing is left over. The count stays 1, for the pair (2, 2).

### Cost

A prime `n` is the slowest case, because nothing gets smaller. Then `p` climbs to the square root of `n`: O(√n) time. For the largest `n` that is about 100 tests, not 100 million. Only a few numbers are kept, so it is O(1) space.
