## Pattern

Work through divisors in pairs, so the search only has to reach the square root.

## Key insight

A divisor below the square root always has a partner above it, and the partner is the number divided by the divisor. Checking up to the root finds every pair, so the work is about the square root of the number instead of the number itself.

## Questions that lead there

1. What exactly does the definition ask you to add up?
2. How would you find every divisor by testing candidates one at a time? About how many tests is that near 100,000,000?
3. If `d` divides `num`, what else divides it?
4. Of a pair, which member can be large and which must be small?
5. How far up do you have to look before you have met every pair?
6. What happens to a pair whose two members are the same number?

## Traps

- **Counting the number itself.** Ask whether the total should include num itself. Let them run `perfect-8128`.
- **Only the small partner.** Ask what else divides the number when d does. Let them run `perfect-8128`.
- **Calling 1 perfect.** Ask whether 1 has any smaller divisors. Let them run `one`.

## Prerequisites

- Loops and the remainder operator.
- Why the divisors of a number mirror each other around its square root.
