## Pattern

Check each candidate in turn against a simple rule, and count the ones that pass.

## Key insight

The limit is small, so the direct check is the method. Work out one number's digit sum, then repeat that for every number in range.

## Questions that lead there

1. How many numbers are in the range, and which ones are they?
2. For one number, how would you get its digit sum?
3. Does the range include the limit itself?
4. What does one check cost, and how many checks do you need?

## Traps

- **Confusing parity with digit sum.** Ask: "Is 10 an even number? Is its digit sum even?" Let them run `parity-trap`.
- **Leaving out the limit.** Ask: "Is num in the range you counted?" Let them run `upper-bound-trap`.
- **Zero digits.** A zero adds nothing to the sum, but the number still counts. Let them run `hundred-one`.

## Prerequisites

- Loops with a counter.
- Getting the digits of an integer, by repeated division by ten or by working with its text.
