## Replace until the value stops changing

The process never says when to stop. Each value leads to another, and a later one might be smaller, or climb back up.

Start by doing what the statement says. One step means splitting `n` into primes and adding them. Try the divisors `d = 2, 3, 4, …` in order. When `d` divides what is left of `n`, divide it out and add `d` to the total. Try the same `d` again before moving on, so a repeated prime is added every time.

Stop as soon as `d × d` is larger than what is left. Every factor below `d` is already out. If the rest split into two factors, both would be `d` or more, and their product would be too big. So a rest above 1 is a prime, and it is added too. Finding primes this way is called trial division.

The picture below runs this on 15. Blue primes were divided out, and orange ones were left over. Watch the line for 8: the prime 2 is added three times.

<figure data-figure="split"></figure>

On the last line, 5 is prime, so its sum is 5 again. Every later step would give 5 too, so we can stop there. But is the last value also the smallest?

### Why the last value is the smallest

A sum of prime factors is never larger than its number. The picture below shows why with 15 boxes. The product 3 × 5 fills three rows of five. The sum 3 + 5 needs only one full row and part of the next.

<figure data-figure="boxes"></figure>

Any two factors of 2 or more fit like this. Put the larger one along the row. There are always at least two rows, and the smaller factor fits in the second. With more factors, turn one `×` into a `+` at a time. The result never grows.

So `n` can only fall or stay. It stays in two cases:

- `n` is prime, so its only prime factor is itself.
- `n` is 4, because 2 + 2 = 4.

The picture below shows the same run on 15, one whole round at a time.

<figure data-figure="falling"></figure>

Once `n` stays the same, it stays for good. Everything before it was larger, so return it.

### The traps

A prime must be added once for each time it divides. On `n = 8`, adding 2 only once gives 2, but the answer is 5.

Don't use "is `n` prime?" as the stopping test. 4 is not prime and becomes 4 again, so that loop never ends on `n = 4`. Comparing the sum with `n` covers both cases.

### Cost

One round tries no divisor above the square root of `n`, which is about 316 for 100,000. After a round, a number that isn't prime falls to about half or less: at most `n / 2 + 2`. So each later round is cheaper than the one before, and the first few do most of the work. No `n` up to 100,000 needs more than 12 rounds. In total that is O(√n) time.

Only `n`, `d`, `total` and what is left are stored, so it is O(1) space.
