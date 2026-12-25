## Pattern

Do the operations by hand once, find what each one finishes, then count those things without doing the operations.

## Key insight

Equal numbers lose the same amount, so they stay equal and reach 0 together. The amount is at most the smallest number above 0, so one operation finishes one value at most. Taking the smallest number itself always finishes one. So the answer is the number of distinct values above 0.

## Questions that lead there

1. Show `question`. Which amounts are allowed in the first operation?
2. Which allowed amount would you take, and why? Show `operations` at its start, then step through the first operation.
3. The two 7s are equal at the start. Can they ever become different? Step on and check.
4. How many colours did each operation finish? Step to the end of `operations`.
5. Could one operation finish two colours at once? Show `at-most-one`, then step through it.
6. What do three colours tell you about the fewest operations, before you do any?
7. How would you get that number while reading the array once? Show `counting`, then step through it.
8. What should happen at a 0? Show `zero-counted`, then step through it.
9. What is the answer when every number is 0?

## Traps

- **Keeping the 0.** Ask: "Which operation finishes a number that is 0 from the start?" Let them run `trap-counting-zeros`, which expects 1, and `single-zero`, which expects 0.
- **Taking off 1 each time.** Ask: "Is 1 the largest amount allowed here?" Let them run `all-equal-positive`, where it takes 6 operations and one is enough.
- **Counting every copy.** Ask: "Do equal numbers ever reach 0 at different times?" Let them run `all-equal-positive`, where counting copies gives 4.

## Prerequisites

- A hash set: adding a value it already has changes nothing.
- Finding the smallest number above 0 in an array.
