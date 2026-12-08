## Pattern

Build the answer bit by bit. Keep every bit the condition needs, and spend the extra count on the bits that are free.

## Key insight

Every element must keep all the bits of `x`, so the extra elements are `x` with some of its zero bits switched on. Counting `n - 1` in binary and placing its bits into the zero bits of `x`, lowest first, gives the smallest last element.

## Questions that lead there

1. What does the AND condition say about every element of the array?
2. Which bits of x can change without breaking that condition?
3. Starting from x, what is the smallest number that keeps all of x's bits?
4. How many extra numbers do you need, and how does n - 1 help you count them?
5. Which of the free bits should you use first, and why?

## Traps

- **Adding n - 1 to x.** Ask whether 5 + 1 still keeps every bit of 5. Let them run `pair-five`.
- **Using only the bits above x.** Ask whether a zero bit inside x can take a bit of n - 1. Let them run `gap-trap`.

## Prerequisites

- Shifts, masks and bitwise AND and OR.
- Binary representation of a number.
- Why an answer can need more than 32 bits.
