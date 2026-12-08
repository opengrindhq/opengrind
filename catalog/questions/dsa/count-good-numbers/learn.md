## Pattern

Count the choices at each position, then multiply them together. When the length is huge, speed up the power.

## Key insight

The positions do not interact. So the count is a product: five for each even position and four for each odd one. Only the number of each kind matters, and raising to a power by repeated squaring handles lengths up to 10¹⁵.

## Questions that lead there

1. For one position, how many digits are allowed, and does that depend on whether the position is even or odd?
2. Do the choices at one position affect the choices at another?
3. So what is the count for a string of length `n`? How many positions are even, and how many are odd?
4. If `n` is 10¹⁵, how many multiplications would a loop need?
5. How can you raise a number to a huge power in about 50 steps?

## Traps

- **Parity swapped.** Ask: "Which positions take the five even digits?" Let them run `seven-positions`.
- **Floats for the powers.** Ask: "How many significant digits does a float keep, and how many does 5 to the 30th power need?" Let them run `sixty-positions`.

## Prerequisites

- Multiplying counts for independent choices.
- Modular arithmetic: keeping each step under a modulus.
- Repeated squaring for a power.
