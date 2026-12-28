## Check every smaller divisor

There is no simple rule that lists the primes. We have to look at each number and ask whether anything divides it.

The simplest way is to take each number `k` from 2 up to `n` and try the divisors 2, 3, 4 and so on. If one of them divides `k` evenly, `k` is not prime. If we get all the way to `k` with no luck, it is prime.

The picture below does this for `n = 10`. The grid has a row for each `k` and a column for each divisor `d`. Watch the rows that turn blue from end to end: those are the primes. 2 is prime too, though its row has nothing to try.

<figure data-figure="whole-row"></figure>

This is correct, because no divisor is skipped before we know the answer. A number like 8 is cheap: 2 divides it, and we stop. A prime is the expensive case, because nothing stops us early.

There are 9,592 primes up to 100,000. Together they cost about 450 million tries. Each of the `n` numbers may need up to `n` tries, so this is O(n²) time. That is far too much work for the largest input, and in Python it runs past the time limit.

## Trial division up to the square root

Do we need the whole row to be sure that a number is prime? Look at the divisors of 100, leaving out 1 and 100 itself. Each one has a partner, and the two multiply to 100.

<figure data-figure="partners"></figure>

If one number of a pair is above 10, the other must be below 10. So trying the numbers up to 10 is certain to find one of the two. And 10 is the square root of 100, the number that gives 100 when multiplied by itself.

The same holds for every `k`. A divisor above the square root of `k` always has a partner below it. So if nothing up to the root divides `k`, nothing after it does, except `k` itself.

In code we don't need to work out the root. We keep trying while `d * d <= k`. This is called trial division.

The picture below runs it on the same numbers. Watch how little of each row is tried before the rest is crossed out.

<figure data-figure="up-to-root"></figure>

The first grid needed 15 tries. This one needs 8, and the gap grows quickly. The prime 99,991 takes 315 tries, down from nearly 100,000.

### Why the root itself must be tried

The root is the last divisor that matters, and sometimes it is the only one. Nothing divides 9 except 1, 3 and 9. So 3 must have its turn, even though 3 × 3 is exactly 9.

Write `d * d < k` and the loop stops one try early. For `n = 9` the picture below keeps 4 and 9 as primes, and returns six numbers where there should be four.

<figure data-figure="one-short"></figure>

Two smaller slips are common. The number 1 is not prime, so the outer loop starts at 2. And `n` is included, so for `n = 3` the list must end with 3.

### Cost

Each number `k` needs at most about √k tries, and there are `n` numbers. That is O(n√n) time, under 3 million tries for the largest input. The list of primes takes up to O(n) space.

For a much larger `n`, there is a faster method, the Sieve of Eratosthenes. It never tests a number on its own. It goes up from 2 and crosses out the multiples of each prime it meets.
