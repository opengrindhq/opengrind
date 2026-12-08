## Pattern

Count how many times one number fits into another, taking steps that grow, so a few big steps replace many small ones.

## Key insight

Subtracting one copy at a time is correct, but the count can be huge. Copies that double in size let a few big subtractions cover most of the dividend. Going back down from the largest copy that fits, each size is used at most once, so the division takes about 32 steps for any 32-bit input.

## Questions that lead there

1. What is the simplest correct loop, and how many steps does it take for a dividend near 2^31 and a divisor of 1?
2. Can one step remove more than one copy of the divisor?
3. If you could take a copy that is twice as big, what would you need to check before taking it?
4. After you take the biggest copy that fits, what is left, and can another copy of that same size still fit?
5. How do you keep track of how many original divisors each copy holds?
6. What sign does the answer need, and what range must you clamp it to at the end?

## Traps

- **Floor rounding for negative quotients.** Ask what your language's division gives for -7 and 2. Let them run `mixed-sign-floor-trap`.
- **The one overflow.** Ask which pair of inputs gives a quotient just above the 32-bit range. Let them run `overflow-min-by-minus-one`.
- **Repeated subtraction at full size.** Ask how long the simple loop takes on `large-wide-quotient`. Let them estimate it before they run it.

## Prerequisites

- Integer division and remainder, and what rounding toward zero means.
- Powers of two and how a binary number is built from them.
