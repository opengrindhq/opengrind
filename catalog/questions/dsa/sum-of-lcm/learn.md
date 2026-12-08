## Pattern

Group terms by their gcd with n. For each divisor m of n, add up the numbers from 1 to m that share no factor with m.

## Key insight

The least common multiple of `i` and `n` is `i` times `n` divided by their gcd. Grouping `i` by that gcd, each group reduces to the numbers from 1 to `m` that share no factor with `m`, where `m` is `n` divided by the gcd. Those sums have a closed form, so the work becomes a loop over the divisors of `n`.

## Questions that lead there

1. What is the least common multiple of two numbers, written with their gcd?
2. Which values of `i` give the same gcd with `n`?
3. Once you divide `i` by that gcd, what range do the values fall in, and what must they share with the divisor?
4. How many numbers from 1 to m share no factor with m, and what do they add up to?
5. Which divisors of n do you need to add over, and can you stop early?

## Traps

- **Multiplying by the number instead of dividing by the gcd.** Ask what the least common multiple of 1 and the number should be. Let them run `example-1`.
- **Counting a square root divisor twice.** Ask what happens to a divisor that pairs with itself. Let them run `square-trap`.
- **Overflow.** Ask how large the running total gets for a prime near 2000. Let them run `overflow-trap`.

## Prerequisites

- Greatest common divisor and least common multiple.
- Divisors of a number, and why they come in pairs.
- Euler's totient at a basic level.
