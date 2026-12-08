## Pattern

A fixed-size array whose values have to move. Work out the final layout first, then fill it in an order that never destroys a value you still need.

## Key insight

Every zero needs one extra slot. Writing from the back of the final layout means each value is copied before anything can overwrite it.

## Questions that lead there

1. How many slots does each zero take up in the result?
2. If you write from the front, which values could you overwrite before you read them?
3. What happens to the last value of the original array?
4. Could you start writing from the end instead? What would you need to know first?
5. How many zeros do you need to count before you start writing?

## Traps

- **Writing the copy over the next value.** Ask: "What happened to the 2 after the zero?" Let them run `overwrite-trap`.
- **Handling only the first zero.** Ask what happens to the second zero's copy. Let them run `second-zero-trap`.
- **Forgetting the array has a fixed length.** Ask where the copy goes when the zero is the last value. Let them run `zero-last`.

## Prerequisites

- Arrays and index arithmetic.
- Reading one list from both ends at once.
