## Pattern

Build the list of primes in order with one pass over a fixed range, instead of testing each number alone.

## Key insight

A composite number always has a prime factor no bigger than its square root, and that factor reaches it when you walk past it. So crossing out the multiples of each prime you meet is enough to find every prime up to the bound.

## Questions that lead there

1. To test one number for primality, how far do you have to divide?
2. If you do that for every number up to the answer, how much work is that?
3. When you find a prime, which numbers can you rule out at once?
4. Can you rule them out before you get to them?
5. After one pass, what is still unmarked, and how do you pick the nth?

## Traps

- **Counting 1 as a prime.** Ask whether 1 has exactly two divisors. Let them run `first-prime`.
- **Forgetting that 2 is prime.** If you only look at odd numbers, what is the second prime? Let them run `second-prime`.
- **Sieving only up to a bound that is too small.** Ask whether the fifth prime fits under twice five. Let them run `fifth-prime`.

## Prerequisites

- Loops over ranges and arrays.
- Basic divisibility, and why a divisor above the square root pairs with one below it.
