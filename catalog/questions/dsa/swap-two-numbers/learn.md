## Pattern

Bit tricks: a swap that uses one operation applied three times, with no spare variable.

## Key insight

Exclusive-or undoes itself. Combine X with Y once, then use the result to pull out one value, and the other value is left behind. Three such steps exchange the two values.

## Questions that lead there

1. If you assign X to Y, which value is lost? What would you need to keep it?
2. Can you combine the two values in one place so that the original can be recovered from the result and the other value?
3. Which operation has the property that applying it twice with the same value gives the original back?
4. What do you get after the three steps? Check it with a pair of your own.
5. Which of your other ideas fail when one value is zero, or when the product is too big for 32 bits?

## Traps

- **Overwriting before saving.** Ask: "After the first assignment, where did the old X go?" Let them run `smallest-pair`.
- **Dividing to swap.** Ask: "What happens to the second step when one value is zero?" Let them run `zero-first`.

## Prerequisites

- Integers in binary, and what the exclusive-or of two bits gives.
- Assignment and the order in which assignments run.
