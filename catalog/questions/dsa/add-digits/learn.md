## Pattern

Repeat a simple step until the result stops changing its shape, then look for what the step leaves unchanged.

## Key insight

Adding up a number's digits keeps its remainder when divided by 9. So the single digit that remains tells you that remainder, with 9 standing in for 0 for any positive number.

## Questions that lead there

1. How many rounds can it take to reach one digit, for the largest input?
2. What do the answers look like for 1 through 9, and for 10 through 18?
3. What does a power of ten leave when divided by 9?
4. If every power of ten leaves 1 when divided by 9, what does that say about a number and its digit sum?
5. So what must the final digit be, compared with the number's remainder?
6. What should happen to zero?

## Traps

- **Summing once.** Ask: "Does one round always leave a single digit?" Let them run `two-rounds`.
- **Taking the remainder straight.** Ask what the remainder gives for a multiple of 9. Let them run `nine-multiple`.
- **Forgetting zero.** Ask what the formula gives for the smallest input. Let them run `zero-input`.

## Prerequisites

- Digits and place value in base ten.
- Remainders, also called modulo.
