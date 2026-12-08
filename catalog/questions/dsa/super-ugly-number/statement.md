A super ugly number is a positive whole number whose prime factors all appear in a given list of primes. The number 1 counts, because it has no prime factors at all.

Given `n` and the list `primes`, return the `n`th super ugly number when they are listed in increasing order. You may assume that answer fits in a signed 32-bit integer.

## Constraints

- `1 <= n <= 10^5`
- `1 <= primes.length <= 100`
- `2 <= primes[i] <= 1000`
- Every `primes[i]` is a prime number.
- The values in `primes` are different and sorted in increasing order.
