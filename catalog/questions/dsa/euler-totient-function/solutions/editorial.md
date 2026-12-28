## Check every number

Testing one number is easy. But `n` can be a billion, and then there are a billion numbers to test.

Start with the plain way. For each `k` from 1 to `n`, find the largest number that divides both `k` and `n`. This is their greatest common divisor, or GCD. When it is 1, they share nothing else, so `k` counts.

The picture below checks each number up to 12. Watch which ones get crossed out.

<figure data-figure="check-each"></figure>

No number is skipped, so the count is right. Each GCD takes O(log n) time, so the whole count takes O(n log n) time and O(1) space. For a billion that is too slow.

## Remove each prime factor

Every number crossed out above is a multiple of 2 or 3, the two primes that divide 12. That is no accident. If `k` shares a factor above 1 with `n`, some prime divides that factor. So that prime divides both.

So we don't need to look at each number. We need the primes of `n`, and how many numbers each one crosses out.

### How many does each prime cross out?

The first prime is simple. If `p` divides `n`, exactly one number in every `p` is a multiple of it.

The second prime is harder, because some of its multiples are already gone. Take `n = 45`, whose primes are 3 and 5. Both 3 and 5 divide 15, and it must not be removed twice.

The picture below crosses out the multiples of 3 first. Then it asks how many multiples of 5 are still standing.

<figure data-figure="same-share"></figure>

So 5 takes one in five of the numbers left, just as it would from the full list. The same argument works for any new prime of `n`. **Each prime `p` removes exactly one `p`-th of whatever still stands.** In code, that is `result -= result / p`, and the division never leaves a remainder.

The answer is called Euler's totient of `n`. As a formula, it is `n` times `(1 - 1/p)` for each different prime `p`.

### Finding the primes

Try `p = 2, 3, 4` and so on. When `p` divides what is left of `n`, divide it out until it no longer goes. This is called trial division. A `p` that divides is always prime, because every smaller factor has already been taken out.

The picture below runs the whole method on 45. The code keeps only the three numbers under the grid. The grid shows what they stand for.

<figure data-figure="take-out"></figure>

### Why it can stop early

The loop stops when `p × p` is more than what is left. Everything below `p` is already out. If the leftover split into two factors, both would be at least `p`, and their product would be too big. So a leftover above 1 is one last prime, and it needs its own removal.

### Where it goes wrong

- **Forgetting the leftover.** On `n = 10`, taking out 2 leaves 5, and the loop stops. Returning now gives 5. The answer is 4.
- **Removing once per division.** 3 goes into 45 twice. Removing a third each time ends at 16. The answer is 24.
- **Taking the share from `n`.** `45 - 45/3 - 45/5` is 21, because 15, 30 and 45 are removed twice.
- **Stopping one short.** On `n = 49`, 7 × 7 is exactly 49, so the test must be `p * p <= m`. With `<`, the code treats 49 as a prime and returns 48. The answer is 42.

### Cost

The loop never tries a `p` above the square root of `n`, about 31,600 for a billion. Each division at least halves what is left, so there are at most 29 of them. That is O(√n) time. Only a few numbers are stored, so it is O(1) space.
