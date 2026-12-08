## Pattern

One pass over the numbers, where a fixed list of four operations is applied in turn and the position in that list is set by how many steps have been taken.

## Key insight

The operation depends only on the step count, not on the number being used. So one counter that goes back to zero after every fourth step, plus one running value, is all the state the loop needs.

## Questions that lead there

1. Write the first three steps for n = 3 by hand. Which integer is used first?
2. Does the operation for an integer depend on the integer, or on its place in the order?
3. How many steps does the loop run for n? Is the work constant per step?
4. What does a divide do to a whole number when the result is not whole?
5. After the subtract step, where does the order go next?

## Traps

- **Counting the order from 1 up.** Ask which integer the first operation is applied to. Let them run `n-3`.
- **Choosing the operation from the integer's own value.** Ask what decides the operation. Let them run `n-4`.
- **Letting the operation counter run past three.** Ask what the count should be after subtract. Let them run `n-5`.
- **Dividing without rounding down.** Ask what a whole-number divide gives when the result is not whole. Let them run `n-3`.

## Prerequisites

- Whole-number arithmetic, including integer division and its rounding.
- A loop with a counter, and using a remainder to wrap that counter.
