A positive integer is super ugly when every prime factor it has is in a given list of primes. The number 1 has no prime factors at all, so it is super ugly too.

Write the super ugly numbers in increasing order, each one once. Given `n` and the list `primes`, return the `n`th number in that list. The first is 1.

The picture below shows the first example, where `n` is 5 and the primes are 2 and 3.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `1 <= primes.length <= 100`
- `2 <= primes[i] <= 1000`
- Every `primes[i]` is a prime number.
- The values in `primes` are different and sorted in increasing order.
- The answer fits in a 32-bit signed integer.
