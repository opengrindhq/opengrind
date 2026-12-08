## Pattern

Fold a sequence into one value with a bitwise operation, one element at a time.

## Key insight

XOR combines two numbers bit by bit, and the order does not matter. So each value can be folded into a single running number as it is generated, with no array kept.

## Questions that lead there

1. Write out the array for a small case. What does the answer need from it?
2. Does the answer depend on the order of the values?
3. Can you combine each value into one number as you build it?
4. What should that number start at?
5. What does the statement say about the step between values?

## Traps

- **Adding instead of XOR.** Ask: "What does adding 5 and 7 give, and what does XOR give?" Let them run `two-terms-add-trap`.
- **Stepping by 1.** Ask: "What values does your loop build when start is 0?" Let them run `two-terms-zero-start`.

## Prerequisites

- Bitwise XOR on integers.
- A loop that builds a sequence from a formula.
