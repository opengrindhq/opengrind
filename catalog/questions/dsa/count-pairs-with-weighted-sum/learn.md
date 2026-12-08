## Pattern

One pass with a lookup: for each later position, ask how many earlier positions would complete a pair.

## Key insight

With the later position fixed, the earlier partner must have one specific weighted value. So you only need counts of the weighted values seen so far, not the positions themselves. Look up before you record, so a position never pairs with itself.

## Questions that lead there

1. How many pairs are there for 100,000 values? Is checking each one fast enough?
2. For a later position, what must the earlier value's weighted form be?
3. Does that depend on which earlier position you pick?
4. If you walk from left to right, what do you need to remember about the positions you have passed?
5. When you reach a position, should you record it before or after you look up its partner? Why?

## Traps

- **Swapping the coefficients.** Ask which position gets the first coefficient and which gets the second. Let them run `order-matters`.
- **Forgetting the coefficient on the earlier value.** Ask what the earlier value contributes to the sum when the first coefficient is not 1. Let them run `coefficient-trap`.
- **Pairing a position with itself.** Ask what happens when you record a value before looking it up. Let them run `many-answers`.

## Prerequisites

- Arrays and a single pass over them.
- Counting with a dictionary or map, including storing a count per key.
