## Pattern

Recognising a shape from a few small cases, then testing the shape directly instead of counting. The brute force counts divisors one by one, and the pattern lets you skip most of that work.

## Key insight

Divisors come in pairs that multiply to n, except when a divisor is the square root of n itself. A number with exactly three divisors has one unpaired square root, plus the two ends 1 and itself. That only happens when n is the square of a prime.

## Questions that lead there

1. Write down the divisors of 4, 9, 25 and 12. Which of them have three?
2. Each divisor below the square root pairs with one above it. What does that say about a square root that is itself a divisor?
3. If n has exactly three divisors, which ones are they, and what does that make n?
4. How do you find the square root of n, and how far do you have to search for a divisor of the root?
5. What must be true of the root for the test to pass?

## Traps

- **Any perfect square.** Ask: "Does 36 have only three divisors?" Let them run `perfect-square-36`.
- **Counting only the small divisors.** Ask: "Which divisors did you stop counting, and what pairs with them?" Let them run `small-divisors-9`.

## Prerequisites

- Remainders and divisibility.
- Square roots of whole numbers.
- Primes, and a divisor search that stops at the square root.
