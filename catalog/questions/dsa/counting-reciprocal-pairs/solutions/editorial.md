## Count the divisors of n squared

Clear the fractions and shift each variable by n. Let `d = x - n`. Then `y - n` must equal `n * n / d`, so `d` has to divide `n * n`. Each positive divisor `d` of `n * n` gives exactly one ordered pair, `(n + d, n + n * n / d)`, and each pair comes from exactly one divisor. The answer is therefore the number of divisors of `n * n`.

## Try every divisor

Test every number from 1 to `n * n` and count the ones that divide `n * n`. This is correct and simple, but at `n` near 10,000 it means about 100 million checks: O(n^2) time, O(1) space.

## Factor and square

The divisor count depends only on the prime exponents. If `n` has prime `p` with exponent `e`, then `n * n` has exponent `2 * e` for `p`, and the choices multiply to a product of `2 * e + 1` terms.

Find the exponents by trial division up to the square root of `n`. Whatever is left above 1 after the loop is a prime with exponent 1, so it contributes a factor of 3. Time is O(sqrt(n)), space O(1).

Walkthrough with `n = 6`. Here `6 = 2 * 3`, so both exponents are 1. The loop divides out the 2, leaving 3, and the loop stops because 3 times 3 is more than 3. The leftover 3 adds a factor of 3. The answer is `3 * 3 = 9`. The divisors of 36 are 1, 2, 3, 4, 6, 9, 12, 18 and 36: nine of them, one pair each.
