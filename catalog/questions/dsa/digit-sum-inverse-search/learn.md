## Pattern

Search a small range of candidates around the target, because the function that maps a candidate to its total grows in a known, bounded way.

## Key insight

The gap between a number and its total is its digit sum. A digit sum is never more than 9 times the number of digits, so an answer can only sit a short way below the target. The search can stop at that bound instead of running to the target.

## Questions that lead there

1. For a number `x`, what is the gap between `x` and `x` plus its digit sum?
2. What is the largest digit sum a number with `d` digits can have?
3. If the answer is `x`, how far below `n` can `x` be?
4. How many candidates does that bound leave when `n` is near a trillion?
5. Can two different numbers have the same total? What does the task ask you to return then?

## Traps

- **Assuming the digit sum is small.** Ask: "How large can the digit sum of a three-digit number be?" Let them run `window-trap`.
- **Stopping at the first answer.** Ask: "Can a second number reach the same n?" Let them run `many-answers-103`.

## Prerequisites

- Decimal digits: splitting a number into digits and summing them.
- Bounding a search range from the size of the numbers involved.
- Returning a sorted list and a sentinel value when there is no answer.
