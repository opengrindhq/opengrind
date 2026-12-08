## Pattern

Binary search on the answer, with a counting function that is easy to evaluate.

## Key insight

Counting how many ugly numbers are at most x is easy: add the multiples of each divisor, then take out the overlaps. That count only grows with x, so the nth ugly number is the smallest x whose count reaches n.

## Questions that lead there

1. If only a is given, how many ugly numbers are at most 20? How would you count that without listing them?
2. When two of the divisors are given, what do their common multiples have in common?
3. If you add the multiples of a, b and c, which numbers have you counted too many times?
4. Can the count ever go down as x grows?
5. So what is the smallest x with a count of at least n, and how can you find it quickly?

## Traps

- **Counting overlaps twice.** Ask which numbers are counted more than once. Let them run `overlap-trap`.
- **Forgetting the numbers divisible by all three.** Ask what the formula says for a multiple of all three. Let them run `triple-overlap-trap`.
- **Walking up one number at a time.** Ask how long that takes when n is near a billion. Let them check `dense-large`.

## Prerequisites

- Inclusion-exclusion for counting.
- The lcm and gcd of two numbers.
- Binary search over a range of integers.
