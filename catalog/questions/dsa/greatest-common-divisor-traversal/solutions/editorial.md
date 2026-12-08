## Link every pair that shares a factor

Treat each position as a node. Two nodes link when their values share a factor above 1. Checking every pair of positions finds every link. A walk from the first position then shows whether all positions were reached.

This is correct, but a list of 100,000 values has about 5 billion pairs, and each pair needs a gcd. The time is O(n² log M), where M is the largest value. The space is O(n).

## Join each value to its prime factors

Two values can reach each other exactly when they share a prime factor. So link each value to its prime factors, not to other values. Two values that share a prime then meet at that prime.

Build a table of the smallest prime factor of every number up to the largest value. For each value, repeatedly take its smallest prime factor, join the value to that prime, and divide that prime out. A value of 1 has no prime factors. With more than one value in the list it can never join anything, so the answer is false straight away.

At the end, every value must be in the same set as the first one. Take `[6, 10, 15]`:

- 6 has the primes 2 and 3, so join 6 to 2 and 6 to 3.
- 10 has the primes 2 and 5, so join 10 to 2 and 10 to 5.
- 15 has the primes 3 and 5, so join 15 to 3 and 15 to 5.

Now 6, 10 and 15 are all in one set, so the answer is true.

The sieve takes O(M log log M) time and O(M) space. Each value then does one union per distinct prime factor, about O(n log M) union steps in total, each nearly constant. The overall time is O(M log log M + n log M), and the space is O(M).
