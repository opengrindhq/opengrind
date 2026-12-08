## Pattern

Turn a family of sums into a question about factors. A run of consecutive numbers has a simple formula, and that formula, once doubled, becomes a product of two numbers that must split in a particular way.

## Key insight

A run of `L` numbers starting at `a` adds up to `L·a + L(L−1)/2`. Doubled, that is `2n = L × (2a + L − 1)`. The two factors differ by `2a − 1`, which is odd, so one factor is even and one is odd. Each way to split `2n` this way gives exactly one run, and the odd factor must divide `n`. So the count is the number of odd divisors of `n`.

## Questions that lead there

1. Write the sum of `L` consecutive numbers starting at `a` as a formula.
2. What does that formula become when you multiply it by two?
3. Why must the two factors have different parity?
4. Given an odd factor of `2n`, how many runs does it give?
5. Which divisors of `n` are the odd ones, and how would you count them quickly?

## Traps

- **Counting every divisor of n.** Ask: "Does an even divisor of n always give a run?" Let them run `billion`.
- **Trying only runs up to the square root of n in length.** Ask how long a run can be before its sum passes n. Let them run `twenty-one`.

## Prerequisites

- The sum of consecutive whole numbers, and the formula for it.
- Factoring a number into primes, and counting its divisors from the exponents.
