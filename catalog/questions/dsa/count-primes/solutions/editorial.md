## Test each number by trial division

For every number k from 2 up to n minus 1, try dividing k by each whole number from 2 up to its square root. If nothing divides it, k is prime. This is simple and correct. But for n near five million it does on the order of n × √n divisions, which is hundreds of millions of divisions, so it is far too slow.

## Sieve of Eratosthenes

Start with every number from 2 to n minus 1 marked as prime. Walk up from 2. If a number is still marked, it is prime, and every multiple of it is composite, so cross out those multiples. A multiple of p that is smaller than p × p has a smaller prime factor and was already crossed out, so the crossing starts at p × p.

Walk through `n = 20`. The numbers 2 to 19 start marked. Going up:

- 2 is marked, so it is prime. Cross out 4, 6, 8, 10, 12, 14, 16, 18.
- 3 is marked, so it is prime. Cross out 9, 15. (12 and 18 were already gone.)
- 4 is gone. 5 is marked, so it is prime. Its square, 25, is past 20, so nothing is crossed out.
- The walk stops at the square root of 20, which is about 4.5.

The marked numbers left are 2, 3, 5, 7, 11, 13, 17 and 19: eight primes.

Each composite number is crossed out once for each of its prime factors, and the work over all primes adds up to about n × log(log n). Time is O(n log log n) and space is O(n) for the flags.
