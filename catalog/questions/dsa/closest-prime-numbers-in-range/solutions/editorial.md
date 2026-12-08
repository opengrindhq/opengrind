## Test each number by trial division

For each number from `left` to `right`, check whether it is prime by dividing it by every number up to its square root. Keep the primes in order, and for each new prime compare its gap with the previous prime. Keep the pair with the smallest gap.

This is correct. A number of size n needs about √n divisions to test, so the time is O((right - left) × √right): up to about a thousand divisions for each of a million numbers. It does far more work than the sieve, which finds every prime in one shared pass. Space is O(1) beyond the output.

## Mark the composites once, then scan the primes

First, mark every composite up to `right`. Start with every number marked as prime, then for each prime p from 2 up to √right, mark p × p, p × p + p, and so on as not prime. A composite is struck out once for each of its small prime factors, so each number is struck only a few times.

Next, walk the numbers from `left` to `right`. Keep the previous prime you saw. Each new prime forms a pair with it. The closest pair must be a pair of neighbouring primes, so this scan finds the answer. Replace the best pair only when the gap is strictly smaller. Then a tie keeps the pair that came first, which has the smallest first prime.

Take `left = 20` and `right = 40`. The marked sieve leaves 23, 29, 31 and 37 inside the range. The walk gives:

| Pair | Gap | Best so far |
|---|---|---|
| 23, 29 | 6 | 23, 29 |
| 29, 31 | 2 | 29, 31 |
| 31, 37 | 6 | 29, 31 |

The answer is 29 and 31.

The sieve costs O(right × log log right) time and O(right) space. The scan adds only O(right - left) more steps.
