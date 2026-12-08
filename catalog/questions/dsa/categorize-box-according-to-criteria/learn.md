## Pattern

Break a rule with several conditions into independent yes-or-no checks, then combine the results.

## Key insight

Two properties each have their own threshold. Once each one is a yes or a no, the answer is one of four combinations, and each combination has its own label. The thresholds are inclusive, and the volume can be far larger than any single side.

## Questions that lead there

1. How many separate properties decide the label?
2. For bulky, how many different ways can a box qualify?
3. Does a threshold count when the value is exactly equal to it?
4. How large can the product of three sides get, and what does that mean for the integer you use?

## Traps

- **Only the volume for bulky.** Ask whether one long side is enough. Let them run `side-exactly-10000`.
- **Strict comparison for mass.** Ask whether 100 counts as heavy. Let them run `mass-exactly-100`.
- **Overflow.** Ask what a 32-bit product does past its maximum. Let them run `volume-wraps-in-32-bits`.

## Prerequisites

- Comparisons and boolean conditions.
- Integer size limits in the language you use.
