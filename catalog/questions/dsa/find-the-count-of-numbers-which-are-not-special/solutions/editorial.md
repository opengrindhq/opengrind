## Test each number

For every number in the range, count its divisors. Check candidates up to the square root, and pair each small divisor `d` with its partner `x / d`. A number with exactly two proper divisors has exactly three divisors in all, counting 1 and itself, so it is special exactly when that count is three.

This is correct. Each number takes about the square root of its size to check, so the time is O((r − l + 1) · √r), with O(1) space. For a range of a billion numbers, it is far too slow.

## Only squares of primes are special

A number with exactly three divisors must be the square of a prime. Its divisors are 1, `p` and `p × p`, which covers the three. Any other shape gives more divisors. A prime cubed has four, and two different primes multiplied together have four.

So the special numbers in a range are the squares `p × p` with `p` prime and `l ≤ p × p ≤ r`.

## Sieve up to the square root

Since `r` is at most 10⁹, every special number is at most 10⁹, so each `p` is at most √r, about 31,600. Sieve the primes up to the square root of `r`. Then count the primes `p` whose square is at least `l`. Each such square is also at most `r`, so it is in range. The answer is the size of the range minus that count.

Take `l = 10` and `r = 25`. The square root of 25 is 5, and the primes up to 5 are 2, 3 and 5. Their squares are 4, 9 and 25. Only 25 is at least 10, so one number is special. The range holds 16 numbers, so the answer is 15.

The sieve costs O(√r · log log r) time and O(√r) space. There are under 3,500 primes below the root, so the count is small.
